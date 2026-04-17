# Step 2: Move Shared (Tags) into MauiMudBlazor.Shared
# One-off historical migration helper. Prefer paths relative to this repo.
$RepoRoot = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
$sourcePath = "$RepoRoot\MauiMudBlazor\Features\Shared\Tags"
$targetPath = "$RepoRoot\MauiMudBlazor.Shared"

Write-Host "Moving Shared Tags to MauiMudBlazor.Shared project..."

# Create directory structure in target
New-Item -ItemType Directory -Force -Path "$targetPath\Models" | Out-Null
New-Item -ItemType Directory -Force -Path "$targetPath\Services" | Out-Null
New-Item -ItemType Directory -Force -Path "$targetPath\Components" | Out-Null

# Move Models
Move-Item "$sourcePath\Models\TagListSyncHelper.cs" "$targetPath\Models\" -Force
Move-Item "$sourcePath\Models\TagSelectorEvents.cs" "$targetPath\Models\" -Force

# Move Services
Move-Item "$sourcePath\Services\IconHelper.cs" "$targetPath\Services\" -Force
Move-Item "$sourcePath\Services\ITagColorService.cs" "$targetPath\Services\" -Force
Move-Item "$sourcePath\Services\TagColorService.cs" "$targetPath\Services\" -Force

# Move Components
Move-Item "$sourcePath\Components\IconPicker.razor" "$targetPath\Components\" -Force
Move-Item "$sourcePath\Components\TagChips.razor" "$targetPath\Components\" -Force
Move-Item "$sourcePath\Components\TagChips.razor.cs" "$targetPath\Components\" -Force
Move-Item "$sourcePath\Components\TagComposer.razor" "$targetPath\Components\" -Force
Move-Item "$sourcePath\Components\TagComposer.razor.cs" "$targetPath\Components\" -Force
Move-Item "$sourcePath\Components\TagComposer.razor.css" "$targetPath\Components\" -Force
Move-Item "$sourcePath\Components\TagSelector.razor" "$targetPath\Components\" -Force
Move-Item "$sourcePath\Components\TagSelector.razor.cs" "$targetPath\Components\" -Force
Move-Item "$sourcePath\Components\TagSelectorEditPanel.razor" "$targetPath\Components\" -Force
Move-Item "$sourcePath\Components\TagSelectorEditPanel.razor.cs" "$targetPath\Components\" -Force
Move-Item "$sourcePath\Components\TagSelectorFilterPanel.razor" "$targetPath\Components\" -Force
Move-Item "$sourcePath\Components\TagSelectorFilterPanel.razor.cs" "$targetPath\Components\" -Force

# Remove empty source directories
Remove-Item "$sourcePath" -Recurse -Force -ErrorAction SilentlyContinue

Write-Host "Shared Tags moved successfully."
