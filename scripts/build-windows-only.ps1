# Builds the MAUI app for Windows without building the full solution.

param(
    [string]$Configuration = "Debug",
    [string]$Verbosity = "minimal"
)

$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path $PSScriptRoot -Parent
$project = Join-Path $repoRoot 'MauiMudBlazor\MauiMudBlazor.App.csproj'
$targetFramework = 'net10.0-windows10.0.19041.0'
$outputDirectory = Join-Path $repoRoot "MauiMudBlazor\bin\$Configuration\$targetFramework"

Write-Host "=== Building MAUI Application for Windows Only ===" -ForegroundColor Green
Write-Host "Configuration: $Configuration" -ForegroundColor Yellow
Write-Host "Verbosity: $Verbosity" -ForegroundColor Yellow
Write-Host "Target: MauiMudBlazor.App.csproj (Windows only)" -ForegroundColor Yellow
Write-Host ""

Push-Location $repoRoot
try {
    & dotnet build $project --configuration $Configuration --verbosity $Verbosity --framework $targetFramework
    $exitCode = $LASTEXITCODE
}
finally {
    Pop-Location
}

if ($exitCode -eq 0) {
    Write-Host ""
    Write-Host "Build completed successfully!" -ForegroundColor Green
    Write-Host "Output location: $outputDirectory" -ForegroundColor Gray
} else {
    Write-Host ""
    Write-Host "Build failed!" -ForegroundColor Red
    exit $exitCode
}
