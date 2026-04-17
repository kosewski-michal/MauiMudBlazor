# Run from the repository root:
#   .\scripts\run-blazor-web.ps1
# Starts the Blazor web host with hot reload (http://localhost:5262).

$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path $PSScriptRoot -Parent
$project = Join-Path $repoRoot 'MauiMudBlazor.Web\MauiMudBlazor.Web.csproj'

Write-Host "=== Starting Blazor web host with hot reload ===" -ForegroundColor Green
Write-Host "Open the localhost URL printed by ASP.NET Core in your browser." -ForegroundColor Yellow

# MAUI-linked assets include paths that are not under the web project's wwwroot.
$previousPollingWatcher = $env:DOTNET_USE_POLLING_FILE_WATCHER
$env:DOTNET_USE_POLLING_FILE_WATCHER = '1'

Push-Location $repoRoot
try {
    & dotnet watch run --project $project --launch-profile http
    $exitCode = $LASTEXITCODE
}
finally {
    Pop-Location
    if ($null -eq $previousPollingWatcher) {
        Remove-Item Env:\DOTNET_USE_POLLING_FILE_WATCHER
    }
    else {
        $env:DOTNET_USE_POLLING_FILE_WATCHER = $previousPollingWatcher
    }
}

if ($exitCode -ne 0) {
    exit $exitCode
}
