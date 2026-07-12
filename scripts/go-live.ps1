<#
.SYNOPSIS
    One-command guided deploy of Catalog Platform to Azure.

.DESCRIPTION
    Walks you through every stage from GOING-LIVE.md, automating what
    can be automated and pausing for what can't (the Cloudflare buy +
    DNS records).

    Stages:
      1. Verify prerequisites (az, dotnet, curl, dig/Resolve-DnsName)
      2. Sign in to Azure
      3. Confirm domain choice (or skip to *.azurewebsites.net)
      4. Provision Azure infrastructure
      5. Publish API + Web code
      6. Show DNS records to paste at Cloudflare, wait for you
      7. Poll DNS until it resolves
      8. Bind domain + provision HTTPS

    Safe to interrupt and resume — every stage is idempotent.

.EXAMPLE
    .\scripts\go-live.ps1
.EXAMPLE
    .\scripts\go-live.ps1 -Domain duckamentory.com
.EXAMPLE
    .\scripts\go-live.ps1 -SkipDomain
.EXAMPLE
    .\scripts\go-live.ps1 -Resume
#>

param(
    [string] $Domain          = "",
    [switch] $SkipDomain,
    [switch] $Resume,
    [string] $ResourceGroup   = "rg-catalog-dev",
    [string] $Location        = "westeurope"
)

# Don't use $ErrorActionPreference = Stop — we want graceful failure handling.

# Keep the terminal window open if the script exits unexpectedly.
# Helps when running by double-click, where the window normally closes immediately.
trap {
    Write-Host ""
    Write-Host "Unhandled error in script:" -ForegroundColor Red
    Write-Host $_ -ForegroundColor Red
    Write-Host ""
    Write-Host "Press Enter to close this window..."
    [void](Read-Host)
}

# ── Visual helpers ──────────────────────────────────────────────────
function Write-Stage($msg) { Write-Host ""; Write-Host "━━━ $msg ━━━" -ForegroundColor Blue; Write-Host "" }
function Write-Step($msg)  { Write-Host "▸ $msg" }
function Write-Ok($msg)    { Write-Host "✓ $msg" -ForegroundColor Green }
function Write-Warn2($msg) { Write-Host "⚠ $msg" -ForegroundColor Yellow }
function Write-Err($msg)   { Write-Host "✗ $msg" -ForegroundColor Red }

function Pause-ForUser($msg = "Press Enter to continue, Ctrl-C to abort...") {
    # Read-Host needs a single positional prompt — passing it via -NoNewline
    # + bare Read-Host has caused silent exits on some PowerShell setups.
    [void](Read-Host -Prompt "? $msg")
}

function Confirm-User($msg, $default = "y") {
    $hint = if ($default -eq "y") { "[Y/n]" } else { "[y/N]" }
    while ($true) {
        $reply = Read-Host -Prompt "? $msg $hint"
        if (-not $reply) { $reply = $default }
        switch -Regex ($reply) {
            "^[Yy]" { return $true }
            "^[Nn]" { return $false }
            default { Write-Warn2 "Please answer y or n." }
        }
    }
}

# ── Setup ───────────────────────────────────────────────────────────
$rootDir = Resolve-Path (Join-Path (Split-Path -Parent $MyInvocation.MyCommand.Path) "..")
Set-Location $rootDir

Clear-Host
Write-Host "Catalog Platform - guided deployment to Azure" -ForegroundColor White
Write-Host ""
Write-Host "This script walks you through everything in GOING-LIVE.md, automating"
Write-Host "what can be automated and pausing for what can't."
Write-Host ""
Write-Host "Manual steps you'll do during this script:"
Write-Host "  - Sign in to Azure (browser opens)"
Write-Host "  - Buy a domain at Cloudflare (only if you don't already own one)"
Write-Host "  - Paste 4 DNS records at Cloudflare (the script shows you exactly which)"
Write-Host ""
Write-Host "Everything else is automated. Total time ~30 minutes."
Write-Host ""
Write-Host "You can interrupt with Ctrl-C and resume with -Resume."
Write-Host ""
Pause-ForUser

# ────────────────────────────────────────────────────────────────────
# STAGE 1 - Prerequisites
# ────────────────────────────────────────────────────────────────────
Write-Stage "1/7  Verifying prerequisites"

$requiredTools = @{
    "az"     = "Azure CLI - https://aka.ms/azcli"
    "dotnet" = ".NET 8 SDK - https://dotnet.microsoft.com/download"
    "curl"   = "curl (built into Win10+)"
}

$missing = 0
foreach ($tool in $requiredTools.Keys) {
    if (Get-Command $tool -ErrorAction SilentlyContinue) {
        Write-Ok "$tool found"
    } else {
        Write-Err "$tool MISSING - install: $($requiredTools[$tool])"
        $missing++
    }
}

if ($missing -gt 0) {
    Write-Err "Install the missing tools, then re-run this script."
    exit 1
}

# .NET 8 specifically
$dotnetVersion = & dotnet --version 2>$null
if ($dotnetVersion -notmatch '^[89]\.') {
    Write-Warn2 "dotnet $dotnetVersion detected - this project targets net8.0. Install .NET 8 SDK."
    if (-not (Confirm-User "Continue anyway?" "n")) { exit 1 }
}

# DNS lookup
if (-not (Get-Command Resolve-DnsName -ErrorAction SilentlyContinue)) {
    Write-Warn2 "Resolve-DnsName not found (Windows-only). DNS verification will be best-effort."
}

Write-Ok "All prerequisites met."

# ────────────────────────────────────────────────────────────────────
# STAGE 2 - Azure sign-in
# ────────────────────────────────────────────────────────────────────
Write-Stage "2/7  Signing in to Azure"

try { $currentSub = az account show --query name -o tsv 2>$null } catch { $currentSub = $null }

if ($currentSub) {
    Write-Ok "Already signed in: $currentSub"
    if (-not (Confirm-User "Use this subscription?" "y")) {
        az account list --query "[].{Name:name, ID:id}" -o table
        $subChoice = Read-Host -Prompt "? Subscription name or ID"
        az account set --subscription "$subChoice"
        if ($LASTEXITCODE -ne 0) { Write-Err "Could not switch subscription."; exit 1 }
        $newSub = az account show --query name -o tsv
        Write-Ok "Switched to: $newSub"
    }
} else {
    Write-Step "Opening browser for az login..."
    az login
    if ($LASTEXITCODE -ne 0) { Write-Err "Sign-in failed."; exit 1 }
    $user = az account show --query user.name -o tsv
    Write-Ok "Signed in as $user"
}

# ────────────────────────────────────────────────────────────────────
# STAGE 3 - Domain
# ────────────────────────────────────────────────────────────────────
Write-Stage "3/7  Domain"

if ($SkipDomain) {
    Write-Ok "Skipping custom domain - site will live at *.azurewebsites.net"
    $Domain = ""
} elseif ([string]::IsNullOrWhiteSpace($Domain)) {
    Write-Host @"
You can deploy now to Azure-assigned URLs (free, no domain needed):
   https://catalog-web-<random>.azurewebsites.net

Or use a custom domain you own - like duckamentory.com - which gives you
a real URL plus free auto-renewing HTTPS.

If you don't own a domain yet:
  1. Go to https://dash.cloudflare.com -> Domain Registration -> Register Domains
  2. Buy duckamentory.com (about `$10/year, sold at cost)
  3. Come back here and tell us the domain

"@
    $Domain = Read-Host -Prompt "? Domain (e.g. duckamentory.com), or 'skip' to use Azure URLs"
    if ($Domain -eq "skip" -or [string]::IsNullOrWhiteSpace($Domain)) {
        $SkipDomain = $true
        $Domain = ""
        Write-Ok "Will use Azure URLs only."
    }
}

$webHostname = ""
$apiHostname = ""
if (-not [string]::IsNullOrWhiteSpace($Domain)) {
    $webHostname = $Domain
    $apiHostname = "api.$Domain"
    Write-Ok "Web will live at: https://$webHostname"
    Write-Ok "API will live at: https://$apiHostname"
}

# ────────────────────────────────────────────────────────────────────
# STAGE 4 - Provision
# ────────────────────────────────────────────────────────────────────
Write-Stage "4/7  Provisioning Azure infrastructure"

if ($Resume -and (Test-Path "deploy.outputs.json")) {
    Write-Ok "Found deploy.outputs.json - skipping provisioning (run without -Resume to re-deploy)."
} else {
    Write-Step "Running setup-azure.ps1 (this takes 2-4 minutes)..."
    & "$rootDir\scripts\setup-azure.ps1" -ResourceGroup $ResourceGroup -Location $Location
    if ($LASTEXITCODE -ne 0) {
        Write-Err "Provisioning failed."
        exit 1
    }
}

if (-not (Test-Path "deploy.outputs.json")) {
    Write-Err "deploy.outputs.json missing - provisioning didn't complete."
    exit 1
}

$outputs       = Get-Content "deploy.outputs.json" | ConvertFrom-Json
$apiName       = $outputs.apiAppName.value
$webName       = $outputs.webAppName.value
$apiDefaultUrl = $outputs.apiDefaultUrl.value
$webDefaultUrl = $outputs.webDefaultUrl.value
$webInboundIp  = $outputs.webInboundIp.value
$apiVerifyId   = $outputs.apiCustomDomainVerificationId.value
$webVerifyId   = $outputs.webCustomDomainVerificationId.value
$apiDefaultHost = $apiDefaultUrl -replace '^https://', ''

Write-Ok "Provisioned: $apiName and $webName"

# ────────────────────────────────────────────────────────────────────
# STAGE 5 - Publish
# ────────────────────────────────────────────────────────────────────
Write-Stage "5/7  Publishing code"

Write-Step "Running publish-azure.ps1 (this takes 2-3 minutes)..."
& "$rootDir\scripts\publish-azure.ps1"
if ($LASTEXITCODE -ne 0) { Write-Err "Publish failed."; exit 1 }

Write-Step "Waiting for site to come online (up to 90 seconds)..."
$healthy = $false
for ($i = 1; $i -le 30; $i++) {
    try {
        $resp = Invoke-WebRequest -Uri "$apiDefaultUrl/health" -SkipCertificateCheck -TimeoutSec 3 -UseBasicParsing -ErrorAction Stop
        if ($resp.StatusCode -eq 200) { $healthy = $true; break }
    } catch { }
    Write-Host "." -NoNewline
    Start-Sleep -Seconds 3
}
Write-Host ""

if ($healthy) {
    Write-Ok "API is healthy."
} else {
    Write-Warn2 "API didn't respond to /health within 90s. First request can be slow on cold start."
    Write-Warn2 "If it stays down, tail the logs:"
    Write-Warn2 "  az webapp log tail -g $ResourceGroup -n $apiName"
}

Write-Host ""
Write-Ok "Your site is live at the Azure default URL:"
Write-Host "   $webDefaultUrl" -ForegroundColor White
Write-Host ""

if ($SkipDomain) {
    Write-Host "You're done! Skipping custom domain." -ForegroundColor Green
    Write-Host ""
    Write-Host "To add a custom domain later: re-run with -Domain duckamentory.com"
    Write-Host ""
    Write-Host "Sign in with: admin@catalog.local / Admin#12345"
    Write-Host "Find the 2FA code in the API log stream:"
    Write-Host "   az webapp log tail -g $ResourceGroup -n $apiName"
    exit 0
}

# ────────────────────────────────────────────────────────────────────
# STAGE 6 - DNS records
# ────────────────────────────────────────────────────────────────────
Write-Stage "6/7  DNS records - manual step at Cloudflare"

Write-Host @"
The site works at the Azure URL. To use $Domain, paste these
4 records into Cloudflare's DNS panel:

  https://dash.cloudflare.com -> $Domain -> DNS -> Records -> Add record

  ┌─────────────────────────────────────────────────────────────────┐
  │  TYPE   NAME          CONTENT                                   │
  ├─────────────────────────────────────────────────────────────────┤
  │  A      @             $webInboundIp
  │  TXT    asuid         $webVerifyId
  │  CNAME  api           $apiDefaultHost
  │  TXT    asuid.api     $apiVerifyId
  └─────────────────────────────────────────────────────────────────┘

"@
Write-Warn2 "Critical: for the A and CNAME records, click the orange cloud icon"
Write-Warn2 "          so it turns GREY ('DNS only'). Otherwise Cloudflare's"
Write-Warn2 "          proxy will block SSL cert provisioning in the next step."
Write-Host ""
Write-Host "          (TXT records have no toggle - they're fine as-is.)"
Write-Host ""

Pause-ForUser "Once all 4 records are saved at Cloudflare, press Enter..."

# Poll DNS
Write-Step "Checking DNS propagation (this can take 1-10 minutes)..."

$dnsOk = $false
$apexResult = ""
$apiResult = ""

for ($attempt = 1; $attempt -le 60; $attempt++) {
    try { $apexResult = (Resolve-DnsName $Domain -Type A -ErrorAction Stop | Select -First 1).IPAddress } catch { $apexResult = "" }
    try { $apiResult  = (Resolve-DnsName $apiHostname -Type CNAME -ErrorAction Stop | Select -First 1).NameHost } catch { $apiResult = "" }

    if ($apexResult -and $apiResult) { $dnsOk = $true; break }

    if ($attempt % 5 -eq 0) {
        Write-Host "  Still waiting... (apex='$apexResult', api='$apiResult')"
    } else {
        Write-Host "." -NoNewline
    }
    Start-Sleep -Seconds 10
}
Write-Host ""

if (-not $dnsOk) {
    Write-Warn2 "DNS hasn't propagated yet."
    Write-Host "  Apex      $Domain -> '$apexResult'"
    Write-Host "  Subdomain $apiHostname -> '$apiResult'"
    Write-Host ""
    Write-Host "Possible causes:"
    Write-Host "  - Records aren't saved at Cloudflare yet"
    Write-Host "  - Records are still propagating - try again in 5 minutes"
    Write-Host "  - Wrong record content - recompare with the table above"
    Write-Host ""
    if (-not (Confirm-User "Try binding anyway?" "n")) {
        Write-Host "Re-run with -Resume once DNS is ready."
        exit 1
    }
} else {
    Write-Ok "DNS resolves: apex=$apexResult, api=$apiResult"
}

# ────────────────────────────────────────────────────────────────────
# STAGE 7 - Bind + HTTPS
# ────────────────────────────────────────────────────────────────────
Write-Stage "7/7  Binding domain + provisioning HTTPS"

Write-Step "Re-running setup-azure.ps1 with -WithDomain (2-3 minutes)..."

& "$rootDir\scripts\setup-azure.ps1" `
    -WithDomain `
    -ResourceGroup $ResourceGroup `
    -Location $Location `
    -WebHostname $webHostname `
    -ApiHostname $apiHostname

if ($LASTEXITCODE -ne 0) {
    Write-Err "Domain binding failed."
    Write-Host ""
    Write-Host "Most common reasons:"
    Write-Host "  - DNS isn't fully propagated - wait 5 minutes and retry:"
    Write-Host "      .\scripts\go-live.ps1 -Domain $Domain -Resume"
    Write-Host "  - A or CNAME records still orange-cloud at Cloudflare"
    Write-Host "  - TXT records have wrong values"
    exit 1
}

# ────────────────────────────────────────────────────────────────────
# Done
# ────────────────────────────────────────────────────────────────────
Write-Host ""
Write-Host "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━" -ForegroundColor Green
Write-Host "                    You're live!" -ForegroundColor Green
Write-Host "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━" -ForegroundColor Green
Write-Host ""
Write-Host "  Web:     https://$webHostname"
Write-Host "  API:     https://$apiHostname"
Write-Host ""
Write-Host "  Sign in: admin@catalog.local / Admin#12345"
Write-Host "  2FA code lands in the API log stream:"
Write-Host "     az webapp log tail -g $ResourceGroup -n $apiName"
Write-Host ""

if (Confirm-User "Open https://$webHostname in your browser now?" "y") {
    Start-Process "https://$webHostname"
}

Write-Host ""
Write-Host "To tear everything down later:"
Write-Host "   az group delete --name $ResourceGroup --yes"
Write-Host ""
