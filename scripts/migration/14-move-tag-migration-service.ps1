# Step 14: Move TagMigrationService into Services (MAUI-dependent)
# One-off historical migration helper. Prefer paths relative to this repo.
$RepoRoot = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
$sourcePath = "$RepoRoot\MauiMudBlazor.Data\Migrations\TagMigrationService.cs"
$targetPath = "$RepoRoot\MauiMudBlazor.Services"

Write-Host "Moving TagMigrationService to MauiMudBlazor.Services project..."

# Move TagMigrationService to Services
Move-Item $sourcePath $targetPath -Force

Write-Host "TagMigrationService moved successfully."
