<#
.SYNOPSIS
    Build, zip, and ZIP-deploy the Catalog Platform to its Azure App Services.

.DESCRIPTION
    Reads app names from deploy.outputs.json (created by setup-azure.ps1).

.EXAMPLE
    .\scripts\publish-azure.ps1
#>
param(
    [string] $ResourceGroup = $env:RESOURCE_GROUP,
    [string] $ApiAppName    = $env:API_APP_NAME,
    [string] $WebAppName    = $env:WEB_APP_NAME
)

$ErrorActionPreference = "Stop"

$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$rootDir   = Resolve-Path (Join-Path $scriptDir "..")
Set-Location $rootDir

if ((Test-Path "deploy.outputs.json") -and (-not $ApiAppName -or -not $WebAppName)) {
    $o = Get-Content "deploy.outputs.json" | ConvertFrom-Json
    if (-not $ApiAppName) { $ApiAppName = $o.apiAppName.value }
    if (-not $WebAppName) { $WebAppName = $o.webAppName.value }
}
if (-not $ResourceGroup) { $ResourceGroup = "rg-catalog-dev" }

if (-not $ApiAppName -or -not $WebAppName) {
    throw "App names not found. Run setup-azure.ps1 first, or pass -ApiAppName/-WebAppName."
}

Write-Host "Resource group: $ResourceGroup"
Write-Host "API app:        $ApiAppName"
Write-Host "Web app:        $WebAppName"
Write-Host

foreach ($tool in @("dotnet","az")) {
    if (-not (Get-Command $tool -ErrorAction SilentlyContinue)) { throw "'$tool' not in PATH." }
}

$publishRoot = Join-Path $rootDir "publish"
if (Test-Path $publishRoot) { Remove-Item -Recurse -Force $publishRoot }
New-Item -ItemType Directory -Path $publishRoot | Out-Null

Write-Host "Publishing API..."
dotnet publish src/Catalog.Api/Catalog.Api.csproj `
    -c Release -o "$publishRoot/api" `
    --no-self-contained -p:UseAppHost=false

Write-Host "Publishing Web..."
dotnet publish src/Catalog.Web/Catalog.Web.csproj `
    -c Release -o "$publishRoot/web" `
    --no-self-contained -p:UseAppHost=false

Write-Host "Zipping..."
Compress-Archive -Path "$publishRoot/api/*" -DestinationPath "$publishRoot/api.zip" -Force
Compress-Archive -Path "$publishRoot/web/*" -DestinationPath "$publishRoot/web.zip" -Force

Write-Host "Deploying API → $ApiAppName"
az webapp deploy --resource-group $ResourceGroup --name $ApiAppName `
    --src-path "$publishRoot/api.zip" --type zip

Write-Host "Deploying Web → $WebAppName"
az webapp deploy --resource-group $ResourceGroup --name $WebAppName `
    --src-path "$publishRoot/web.zip" --type zip

$apiHost = az webapp show -g $ResourceGroup -n $ApiAppName --query defaultHostName -o tsv
$webHost = az webapp show -g $ResourceGroup -n $WebAppName --query defaultHostName -o tsv

Write-Host @"

──────────────────────────────────────────────────────────
  Published.

  API:  https://$apiHost
  Web:  https://$webHost

  First request will be slow (cold start + catalog imports).
  Tail logs:  az webapp log tail -g $ResourceGroup -n $ApiAppName
──────────────────────────────────────────────────────────

"@
