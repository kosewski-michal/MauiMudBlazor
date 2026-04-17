# Step 4: Move root Services into MauiMudBlazor.Services
# One-off historical migration helper. Prefer paths relative to this repo.
$RepoRoot = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
$sourcePath = "$RepoRoot\MauiMudBlazor\Services"
$targetPath = "$RepoRoot\MauiMudBlazor.Services"

Write-Host "Moving Services folder to MauiMudBlazor.Services project..."

# Move all files from Services
Move-Item "$sourcePath\*" "$targetPath\" -Force

# Remove empty source directory
Remove-Item "$sourcePath" -Recurse -Force -ErrorAction SilentlyContinue

Write-Host "Services folder moved successfully."
