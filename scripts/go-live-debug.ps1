<#
.SYNOPSIS
    Debug version of go-live.ps1. Logs every check and pause.
    Run this if the real script stops silently.

.EXAMPLE
    .\scripts\go-live-debug.ps1
#>

# Don't use $ErrorActionPreference = Stop — we want to see failures, not bail.
$ErrorActionPreference = "Continue"

function Log($msg) {
    Write-Host "[DEBUG] $msg" -ForegroundColor Cyan
}

Log "Script started. PowerShell version: $($PSVersionTable.PSVersion)"
Log "Execution policy (current scope): $(Get-ExecutionPolicy -Scope Process)"
Log "Execution policy (user scope):    $(Get-ExecutionPolicy -Scope CurrentUser)"
Log "Working directory: $PWD"
Log "Script directory:  $(Split-Path -Parent $MyInvocation.MyCommand.Path)"

# ── Tool check ──────────────────────────────────────────────────────
Log ""
Log "Checking tools…"

foreach ($tool in "az","dotnet","curl") {
    $cmd = Get-Command $tool -ErrorAction SilentlyContinue
    if ($cmd) {
        Log "  ${tool}: found at $($cmd.Source) (type: $($cmd.CommandType))"
    } else {
        Log "  ${tool}: NOT FOUND"
    }
}

# ── First Read-Host test ────────────────────────────────────────────
Log ""
Log "Testing Read-Host… type something and press Enter."
$test = Read-Host "Type anything"
Log "You typed: '$test' (length: $($test.Length))"

# ── az subcommand test ──────────────────────────────────────────────
Log ""
Log "Testing 'az account show' (will fail if not signed in — that's OK):"
$accountJson = az account show 2>&1
Log "  exit code: $LASTEXITCODE"
Log "  first line of output: $($accountJson | Select-Object -First 1)"

# ── A second Read-Host to make sure it didn't crash ─────────────────
Log ""
Log "Press Enter to finish the debug test."
Read-Host
Log "Done. If you saw all the above lines, your environment is OK and the bug is in the main script."
