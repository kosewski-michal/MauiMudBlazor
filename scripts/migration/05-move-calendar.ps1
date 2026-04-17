# Step 5: Move Calendar feature
# One-off historical migration helper. Prefer paths relative to this repo.
$RepoRoot = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
$sourcePath = "$RepoRoot\MauiMudBlazor\Features\Calendar"
$targetPath = "$RepoRoot\MauiMudBlazor.Features.Calendar"

Write-Host "Moving Calendar folder to MauiMudBlazor.Features.Calendar project..."

# Create directory structure in target
New-Item -ItemType Directory -Force -Path "$targetPath\Models" | Out-Null
New-Item -ItemType Directory -Force -Path "$targetPath\Services" | Out-Null
New-Item -ItemType Directory -Force -Path "$targetPath\Dialogs" | Out-Null
New-Item -ItemType Directory -Force -Path "$targetPath\Pages" | Out-Null
New-Item -ItemType Directory -Force -Path "$targetPath\Components" | Out-Null

# Move Models
Move-Item "$sourcePath\Models\*" "$targetPath\Models\" -Force

# Move Services
Move-Item "$sourcePath\Services\*" "$targetPath\Services\" -Force

# Move Dialogs
Move-Item "$sourcePath\Dialogs\*" "$targetPath\Dialogs\" -Force

# Move Pages
Move-Item "$sourcePath\Pages\*" "$targetPath\Pages\" -Force

# Move Components (entire folder structure)
Move-Item "$sourcePath\Components\*" "$targetPath\Components\" -Force

# Remove empty source directory
Remove-Item "$sourcePath" -Recurse -Force -ErrorAction SilentlyContinue

Write-Host "Calendar folder moved successfully."
