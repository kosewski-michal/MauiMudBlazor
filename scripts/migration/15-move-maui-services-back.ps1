# Step 15: Move MAUI-dependent services back into the main project
# One-off historical migration helper. Prefer paths relative to this repo.
$RepoRoot = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
$sourcePath = "$RepoRoot\MauiMudBlazor.Services"
$targetPath = "$RepoRoot\MauiMudBlazor"

Write-Host "Moving MAUI-dependent services back to main project..."

# Move MAUI-dependent services
Move-Item "$sourcePath\AudioService.cs" "$targetPath\Services\" -Force
Remove-Item "$sourcePath\TagMigrationService.cs" -Force -ErrorAction SilentlyContinue

Write-Host "MAUI-dependent services moved back to main project."
