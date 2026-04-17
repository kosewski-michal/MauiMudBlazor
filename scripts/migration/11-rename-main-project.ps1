# Step 11: Rename main project file (namespace updates are manual)
# One-off historical migration helper. Prefer paths relative to this repo.
$RepoRoot = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
# This script only renames the .csproj and updates the solution.
# Namespace updates are left to the developer (e.g. in Visual Studio).

$oldProjectPath = "$RepoRoot\MauiMudBlazor\MauiMudBlazor.csproj"
$newProjectPath = "$RepoRoot\MauiMudBlazor\MauiMudBlazor.App.csproj"
$solutionFile = "$RepoRoot\MauiMudBlazor.sln"

Write-Host "Renaming main project MauiMudBlazor to MauiMudBlazor.App..."

# Rename .csproj file
Write-Host "Renaming .csproj file..."
Move-Item $oldProjectPath $newProjectPath -Force

# Update solution file
Write-Host "Updating solution file..."
$solutionContent = Get-Content $solutionFile -Raw
$solutionContent = $solutionContent -replace 'MauiMudBlazor\\MauiMudBlazor\.csproj', 'MauiMudBlazor\MauiMudBlazor.App.csproj'
$solutionContent = $solutionContent -replace '"MauiMudBlazor\.csproj"', '"MauiMudBlazor.App.csproj"'
$solutionContent = $solutionContent -replace 'MauiMudBlazor, ', 'MauiMudBlazor.App, '
Set-Content $solutionFile $solutionContent -NoNewline

Write-Host "Main project renamed successfully."
Write-Host "NOTE: Please update namespaces in Visual Studio manually."
