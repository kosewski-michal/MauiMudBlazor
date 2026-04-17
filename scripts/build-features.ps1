# Build script for Blazor Features projects (platform-independent)
# Use this for quick compilation checks on Windows without building MAUI app

$RepoRoot = Split-Path $PSScriptRoot -Parent
Set-Location $RepoRoot

$projects = @(
    "MauiMudBlazor.Data\MauiMudBlazor.Data.csproj",
    "MauiMudBlazor.Shared\MauiMudBlazor.Shared.csproj",
    "MauiMudBlazor.Services\MauiMudBlazor.Services.csproj",
    "MauiMudBlazor.Features.Calendar\MauiMudBlazor.Features.Calendar.csproj",
    "MauiMudBlazor.Features.Notes\MauiMudBlazor.Features.Notes.csproj",
    "MauiMudBlazor.Features.Todos\MauiMudBlazor.Features.Todos.csproj",
    "MauiMudBlazor.Features.Settings\MauiMudBlazor.Features.Settings.csproj"
)

$failed = $false

foreach ($project in $projects) {
    Write-Host "Building $project..." -ForegroundColor Cyan
    $result = dotnet build $project --no-restore
    
    if ($LASTEXITCODE -ne 0) {
        Write-Host "FAILED: $project" -ForegroundColor Red
        $failed = $true
    } else {
        Write-Host "SUCCESS: $project" -ForegroundColor Green
    }
}

if ($failed) {
    Write-Host "Build FAILED" -ForegroundColor Red
    exit 1
} else {
    Write-Host "All projects built successfully" -ForegroundColor Green
    exit 0
}
