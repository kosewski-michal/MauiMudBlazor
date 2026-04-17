# Step 13: Move Shared folder into MauiMudBlazor.Shared
# One-off historical migration helper. Prefer paths relative to this repo.
$RepoRoot = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
$sourcePath = "$RepoRoot\MauiMudBlazor\Shared"
$targetPath = "$RepoRoot\MauiMudBlazor.Shared"

Write-Host "Moving Shared folder to MauiMudBlazor.Shared project..."

# Move entire Shared folder
Move-Item "$sourcePath\*" "$targetPath\" -Force

# Remove empty source directory
Remove-Item "$sourcePath" -Recurse -Force -ErrorAction SilentlyContinue

Write-Host "Shared folder moved successfully."
