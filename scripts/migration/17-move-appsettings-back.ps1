# Step 17: Move AppSettingsService back into the main project (requires MAUI)
# One-off historical migration helper. Prefer paths relative to this repo.
$RepoRoot = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
$sourcePath = "$RepoRoot\MauiMudBlazor.Services\AppSettingsService.cs"
$targetPath = "$RepoRoot\MauiMudBlazor\Services"

Write-Host "Moving AppSettingsService back to main project..."

# Move AppSettingsService to main project
Move-Item $sourcePath $targetPath -Force

Write-Host "AppSettingsService moved back to main project."
