# Builds a Release APK for Android.

param(
    [string]$Configuration = "Release"
)

$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path $PSScriptRoot -Parent
$project = Join-Path $repoRoot 'MauiMudBlazor\MauiMudBlazor.App.csproj'
$targetFramework = 'net10.0-android'
$outputDirectory = Join-Path $repoRoot "MauiMudBlazor\bin\$Configuration\$targetFramework"

Write-Host "=== Publishing MAUI Application for Android ===" -ForegroundColor Green
Write-Host "Configuration: $Configuration" -ForegroundColor Yellow

Push-Location $repoRoot
try {
    & dotnet publish $project --configuration $Configuration --framework $targetFramework
    $exitCode = $LASTEXITCODE
}
finally {
    Pop-Location
}

if ($exitCode -eq 0) {
    Write-Host "Android publish completed successfully." -ForegroundColor Green
    Write-Host "Output directory: $outputDirectory" -ForegroundColor Gray
} else {
    Write-Host "Android publish failed." -ForegroundColor Red
    exit $exitCode
}
