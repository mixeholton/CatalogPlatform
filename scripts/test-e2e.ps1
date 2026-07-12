<#
.SYNOPSIS
    Run Playwright E2E tests against the local dev server.

.DESCRIPTION
    Starts Catalog.Api + Catalog.Web in the background, waits for /health,
    runs the Catalog.E2ETests project with RunE2E=true, then kills the apps.

.EXAMPLE
    .\scripts\test-e2e.ps1
.EXAMPLE
    $env:HEADED="1"; .\scripts\test-e2e.ps1   # watch the browser work
#>

$ErrorActionPreference = "Stop"

$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$rootDir   = Resolve-Path (Join-Path $scriptDir "..")
Set-Location $rootDir

$apiUrl = $env:CATALOG_API_URL; if (-not $apiUrl) { $apiUrl = "https://localhost:5443" }
$webUrl = $env:CATALOG_WEB_URL; if (-not $webUrl) { $webUrl = "https://localhost:5444" }

$apiLog = Join-Path $rootDir "test-e2e-api.log"
$webLog = Join-Path $rootDir "test-e2e-web.log"

$apiProcess = $null
$webProcess = $null

function Cleanup {
    Write-Host ""
    Write-Host "Stopping background processes..."
    if ($apiProcess -and -not $apiProcess.HasExited) { $apiProcess.Kill($true) }
    if ($webProcess -and -not $webProcess.HasExited) { $webProcess.Kill($true) }
    Write-Host "API log: $apiLog"
    Write-Host "Web log: $webLog"
}

try {
    Write-Host "==> Starting Catalog.Api on $apiUrl"
    $env:ASPNETCORE_URLS = $apiUrl
    $apiProcess = Start-Process -PassThru -FilePath "dotnet" `
        -ArgumentList "run","--project","src/Catalog.Api","--no-launch-profile" `
        -RedirectStandardOutput $apiLog -RedirectStandardError "$apiLog.err" `
        -WindowStyle Hidden

    Write-Host "==> Starting Catalog.Web on $webUrl"
    $env:ASPNETCORE_URLS = $webUrl
    $webProcess = Start-Process -PassThru -FilePath "dotnet" `
        -ArgumentList "run","--project","src/Catalog.Web","--no-launch-profile" `
        -RedirectStandardOutput $webLog -RedirectStandardError "$webLog.err" `
        -WindowStyle Hidden

    $env:ASPNETCORE_URLS = ""  # don't leak into the test process

    Write-Host "==> Waiting for /health on both apps (up to 60s)..."
    $ready = $false
    for ($i = 1; $i -le 60; $i++) {
        $apiOk = $false; $webOk = $false
        try {
            Invoke-WebRequest -SkipCertificateCheck -Uri "$apiUrl/health" -UseBasicParsing -TimeoutSec 2 | Out-Null
            $apiOk = $true
        } catch { }
        try {
            Invoke-WebRequest -SkipCertificateCheck -Uri "$webUrl/" -UseBasicParsing -TimeoutSec 2 | Out-Null
            $webOk = $true
        } catch { }

        if ($apiOk -and $webOk) { Write-Host "    Both up after ${i}s."; $ready = $true; break }
        if ($apiProcess.HasExited) { Write-Host "API exited early. Last log:"; Get-Content $apiLog -Tail 30; exit 1 }
        if ($webProcess.HasExited) { Write-Host "Web exited early. Last log:"; Get-Content $webLog -Tail 30; exit 1 }
        Start-Sleep -Seconds 1
    }

    if (-not $ready) { Write-Host "Apps never became healthy."; Get-Content $apiLog -Tail 50; exit 1 }

    Write-Host "==> Running Playwright tests"
    $env:RunE2E          = "true"
    $env:CATALOG_API_URL = $apiUrl
    $env:CATALOG_WEB_URL = $webUrl

    dotnet test tests/Catalog.E2ETests --configuration Release --logger "console;verbosity=normal"
    $rc = $LASTEXITCODE

    Write-Host ""
    Write-Host "Exit code: $rc"
    exit $rc
}
finally {
    Cleanup
}
