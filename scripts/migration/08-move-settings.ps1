# Step 8: Move Settings feature
# One-off historical migration helper. Prefer paths relative to this repo.
$RepoRoot = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
$sourcePath = "$RepoRoot\MauiMudBlazor\Features\Settings"
$targetPath = "$RepoRoot\MauiMudBlazor.Features.Settings"

Write-Host "Moving Settings folder to MauiMudBlazor.Features.Settings project..."

# Create directory structure in target
New-Item -ItemType Directory -Force -Path "$targetPath\Dialogs" | Out-Null
New-Item -ItemType Directory -Force -Path "$targetPath\Pages" | Out-Null

# Move Dialogs
Move-Item "$sourcePath\Dialogs\*" "$targetPath\Dialogs\" -Force

# Move Pages
Move-Item "$sourcePath\Pages\*" "$targetPath\Pages\" -Force

# Remove empty source directory
Remove-Item "$sourcePath" -Recurse -Force -ErrorAction SilentlyContinue

Write-Host "Settings folder moved successfully."
