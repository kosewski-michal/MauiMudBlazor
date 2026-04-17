# Step 1: Create new Razor Class Library projects
# One-off historical migration helper. Prefer paths relative to this repo.
$RepoRoot = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
$projects = @(
    "MauiMudBlazor.Shared",
    "MauiMudBlazor.Data",
    "MauiMudBlazor.Services",
    "MauiMudBlazor.Features.Calendar",
    "MauiMudBlazor.Features.Notes",
    "MauiMudBlazor.Features.Todos",
    "MauiMudBlazor.Features.Settings",
    "MauiMudBlazor.Features.Test"
)

Write-Host "Creating 8 new Razor Class Library projects..."

foreach ($project in $projects) {
    $projectPath = Join-Path $RepoRoot $project
    Write-Host "Creating project: $project"
    dotnet new razorclasslib -n $project -o $projectPath --force
    if ($LASTEXITCODE -ne 0) {
        Write-Host "Failed to create project: $project" -ForegroundColor Red
    }
}

Write-Host "All projects created successfully."
