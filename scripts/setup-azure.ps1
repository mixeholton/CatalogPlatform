<#
.SYNOPSIS
    Provision the Catalog Platform on Azure.

.DESCRIPTION
    Idempotent. Two-phase rollout for custom domain:

    Phase 1:  .\scripts\setup-azure.ps1
    Phase 2:  .\scripts\setup-azure.ps1 -WithDomain

.EXAMPLE
    .\scripts\setup-azure.ps1 -ResourceGroup rg-catalog-dev
.EXAMPLE
    .\scripts\setup-azure.ps1 -WithDomain
#>
param(
    [string] $ResourceGroup = "rg-catalog-dev",
    [string] $Location      = "westeurope",
    [ValidateSet("dev","staging","prod")] [string] $Environment = "dev",
    [ValidateSet("F1","B1","B2","P0v3","P1v3")] [string] $Sku = "B1",
    [switch] $WithDomain,
    [string] $WebHostname = "duckamentory.com",
    [string] $ApiHostname = "api.duckamentory.com"
)

$ErrorActionPreference = "Stop"

if (-not (Get-Command az -ErrorAction SilentlyContinue)) {
    throw "Azure CLI not found. Install from https://aka.ms/azcli"
}
try { az account show --output none } catch { throw "Not signed in. Run 'az login' first." }

$sub = az account show --query name -o tsv
Write-Host "Subscription:       $sub"
Write-Host "Resource group:     $ResourceGroup"
Write-Host "Location:           $Location"
Write-Host "Environment:        $Environment"
Write-Host "App Service SKU:    $Sku"
Write-Host "With custom domain: $($WithDomain.IsPresent)"
if ($WithDomain) {
    Write-Host "  Web hostname:     $WebHostname"
    Write-Host "  API hostname:     $ApiHostname"
}
Write-Host

$jwtSigningKey = $env:JWT_SIGNING_KEY
if ([string]::IsNullOrWhiteSpace($jwtSigningKey)) {
    $bytes = New-Object byte[] 48
    [System.Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
    $jwtSigningKey = [Convert]::ToBase64String($bytes).Replace("=","").Replace("/","_").Replace("+","-").Substring(0,64)
    Write-Host "Generated JWT signing key: $($jwtSigningKey.Substring(0,8))…"
}

$tmdbKey      = if ($env:TMDB_API_KEY)  { $env:TMDB_API_KEY }  else { "" }
$rawgKey      = if ($env:RAWG_API_KEY)  { $env:RAWG_API_KEY }  else { "" }
$smtpHost     = if ($env:SMTP_HOST)     { $env:SMTP_HOST }     else { "" }
$smtpUsername = if ($env:SMTP_USERNAME) { $env:SMTP_USERNAME } else { "" }
$smtpPassword = if ($env:SMTP_PASSWORD) { $env:SMTP_PASSWORD } else { "" }
$emailFrom    = if ($env:EMAIL_FROM)    { $env:EMAIL_FROM }    else { "no-reply@$WebHostname" }

Write-Host "Ensuring resource group exists..."
az group create --name $ResourceGroup --location $Location --output none

$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$template  = Join-Path (Join-Path $scriptDir "..") "infra/azure/main.bicep"
$deployName = "catalog-$(Get-Date -Format 'yyyyMMdd-HHmmss')"
$enableCustomDomain = if ($WithDomain) { "true" } else { "false" }

Write-Host "Running Bicep deployment (2-4 minutes)..."

$outputsJson = az deployment group create `
    --name $deployName `
    --resource-group $ResourceGroup `
    --template-file $template `
    --parameters `
        environmentName=$Environment `
        appServicePlanSku=$Sku `
        jwtSigningKey=$jwtSigningKey `
        tmdbApiKey=$tmdbKey `
        rawgApiKey=$rawgKey `
        smtpHost=$smtpHost `
        smtpUsername=$smtpUsername `
        smtpPassword=$smtpPassword `
        emailFromAddress=$emailFrom `
        enableCustomDomain=$enableCustomDomain `
        webHostname=$WebHostname `
        apiHostname=$ApiHostname `
    --query 'properties.outputs' `
    -o json

$outputsJson | Out-File -FilePath "deploy.outputs.json" -Encoding utf8
$o = $outputsJson | ConvertFrom-Json

$apiName       = $o.apiAppName.value
$webName       = $o.webAppName.value
$apiDefaultUrl = $o.apiDefaultUrl.value
$webDefaultUrl = $o.webDefaultUrl.value
$webInboundIp  = $o.webInboundIp.value
$apiVerifyId   = $o.apiCustomDomainVerificationId.value
$webVerifyId   = $o.webCustomDomainVerificationId.value
$apiDefaultHost = $apiDefaultUrl -replace '^https://', ''

Write-Host @"

──────────────────────────────────────────────────────────
  Deployment complete.

  API:  $apiDefaultUrl  ($apiName)
  Web:  $webDefaultUrl  ($webName)
"@

if ($WithDomain) {
    Write-Host @"

  Custom domain bound:
    Web:  https://$WebHostname
    API:  https://$ApiHostname

  HTTPS certificates: provisioned (free, auto-renewing).
"@
} else {
    Write-Host @"

──────────────────────────────────────────────────────────
  DNS RECORDS TO ADD AT CLOUDFLARE (duckamentory.com)
──────────────────────────────────────────────────────────

  Open: https://dash.cloudflare.com → duckamentory.com → DNS → Records.
  Add ALL FOUR records below, then re-run with -WithDomain.

   TYPE   NAME         CONTENT
   ─────  ───────────  ────────────────────────────────────────
   A      @            $webInboundIp
   TXT    asuid        $webVerifyId
   CNAME  api          $apiDefaultHost
   TXT    asuid.api    $apiVerifyId

  Cloudflare: click the orange cloud → grey (DNS-only) on the
  A and CNAME records. Otherwise Cloudflare's proxy blocks
  Azure cert validation.

  Then run:  .\scripts\setup-azure.ps1 -WithDomain
──────────────────────────────────────────────────────────
"@
}

Write-Host @"

NEXT STEPS

  1. Publish:                 .\scripts\publish-azure.ps1
  2. Tail logs (2FA codes):   az webapp log tail -n $apiName -g $ResourceGroup
  3. Sign in:                 admin@catalog.local / Admin#12345
──────────────────────────────────────────────────────────

"@
