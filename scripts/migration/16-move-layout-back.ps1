# Step 16: Move Layout back into the main project (depends on Services)
# One-off historical migration helper. Prefer paths relative to this repo.
$RepoRoot = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
$sourcePath = "$RepoRoot\MauiMudBlazor.Shared\Layout"
$targetPath = "$RepoRoot\MauiMudBlazor\Shared"

Write-Host "Moving Layout folder back to main project..."

# Move Layout folder
Move-Item "$sourcePath" "$targetPath\" -Force

Write-Host "Layout folder moved back to main project."
