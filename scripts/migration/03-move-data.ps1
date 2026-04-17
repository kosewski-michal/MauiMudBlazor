# Step 3: Move Data into MauiMudBlazor.Data
# One-off historical migration helper. Prefer paths relative to this repo.
$RepoRoot = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
$sourcePath = "$RepoRoot\MauiMudBlazor\Data"
$targetPath = "$RepoRoot\MauiMudBlazor.Data"

Write-Host "Moving Data folder to MauiMudBlazor.Data project..."

# Create directory structure in target
New-Item -ItemType Directory -Force -Path "$targetPath\Db" | Out-Null
New-Item -ItemType Directory -Force -Path "$targetPath\Entities" | Out-Null
New-Item -ItemType Directory -Force -Path "$targetPath\Helpers" | Out-Null
New-Item -ItemType Directory -Force -Path "$targetPath\Migrations" | Out-Null
New-Item -ItemType Directory -Force -Path "$targetPath\Repositories" | Out-Null
New-Item -ItemType Directory -Force -Path "$targetPath\Services" | Out-Null

# Move Db
Move-Item "$sourcePath\Db\*" "$targetPath\Db\" -Force

# Move Entities
Move-Item "$sourcePath\Entities\*" "$targetPath\Entities\" -Force

# Move Helpers
Move-Item "$sourcePath\Helpers\*" "$targetPath\Helpers\" -Force

# Move Migrations
Move-Item "$sourcePath\Migrations\*" "$targetPath\Migrations\" -Force

# Move Repositories
Move-Item "$sourcePath\Repositories\*" "$targetPath\Repositories\" -Force

# Move Services
Move-Item "$sourcePath\Services\*" "$targetPath\Services\" -Force

# Move TagListNormalizer
Move-Item "$sourcePath\TagListNormalizer.cs" "$targetPath\" -Force

# Remove empty source directory
Remove-Item "$sourcePath" -Recurse -Force -ErrorAction SilentlyContinue

Write-Host "Data folder moved successfully."
