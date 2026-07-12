<#
.SYNOPSIS
    Wrapper around `dotnet ef` for the Catalog Platform.

.EXAMPLE
    .\migrate.ps1 add InitialCreate
    .\migrate.ps1 update
    .\migrate.ps1 remove
    .\migrate.ps1 script
#>

param(
    [Parameter(Position=0)] [string] $Command = "help",
    [Parameter(Position=1)] [string] $Argument = ""
)

$ErrorActionPreference = "Stop"

$Project = "src/Catalog.Infrastructure"
$Startup = "src/Catalog.Api"

switch ($Command) {
    "add" {
        if ([string]::IsNullOrWhiteSpace($Argument)) {
            Write-Error "Usage: .\migrate.ps1 add <Name>"
        }
        dotnet ef migrations add $Argument -p $Project -s $Startup
    }
    "update" {
        if ([string]::IsNullOrWhiteSpace($Argument)) {
            dotnet ef database update -p $Project -s $Startup
        } else {
            dotnet ef database update $Argument -p $Project -s $Startup
        }
    }
    "remove" {
        dotnet ef migrations remove -p $Project -s $Startup
    }
    "script" {
        dotnet ef migrations script -p $Project -s $Startup -o migrate.sql --idempotent
        Write-Host "Wrote migrate.sql"
    }
    "list" {
        dotnet ef migrations list -p $Project -s $Startup
    }
    default {
        @"
migrate.ps1 — wrapper around dotnet ef.

  .\migrate.ps1 add <Name>     create a new migration
  .\migrate.ps1 update [name]  apply migrations (optionally up to a specific one)
  .\migrate.ps1 remove         drop the most recent un-applied migration
  .\migrate.ps1 script         emit an idempotent SQL script to migrate.sql
  .\migrate.ps1 list           list migrations and which are applied
"@
        exit 1
    }
}
