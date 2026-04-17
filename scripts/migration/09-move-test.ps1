# Step 9: Move Test feature (optional)
# One-off historical migration helper. Prefer paths relative to this repo.
$RepoRoot = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
$sourcePath = "$RepoRoot\MauiMudBlazor\Features\Test"
$targetPath = "$RepoRoot\MauiMudBlazor.Features.Test"

Write-Host "Moving Test folder to MauiMudBlazor.Features.Test project..."

# Create directory structure in target
New-Item -ItemType Directory -Force -Path "$targetPath\Pages" | Out-Null

# Move Pages
Move-Item "$sourcePath\Pages\*" "$targetPath\Pages\" -Force

# Remove empty source directory
Remove-Item "$sourcePath" -Recurse -Force -ErrorAction SilentlyContinue

Write-Host "Test folder moved successfully."
