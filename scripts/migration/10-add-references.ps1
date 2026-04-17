# Step 10: Add project references between packages
# One-off historical migration helper. Prefer paths relative to this repo.
$RepoRoot = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path

Write-Host "Adding project references..."

# MauiMudBlazor.Services -> MauiMudBlazor.Data
Write-Host "Adding reference: Services -> Data"
dotnet add "$RepoRoot\MauiMudBlazor.Services\MauiMudBlazor.Services.csproj" reference "$RepoRoot\MauiMudBlazor.Data\MauiMudBlazor.Data.csproj"

# MauiMudBlazor.Features.Calendar -> Shared, Data
Write-Host "Adding reference: Calendar -> Shared"
dotnet add "$RepoRoot\MauiMudBlazor.Features.Calendar\MauiMudBlazor.Features.Calendar.csproj" reference "$RepoRoot\MauiMudBlazor.Shared\MauiMudBlazor.Shared.csproj"
Write-Host "Adding reference: Calendar -> Data"
dotnet add "$RepoRoot\MauiMudBlazor.Features.Calendar\MauiMudBlazor.Features.Calendar.csproj" reference "$RepoRoot\MauiMudBlazor.Data\MauiMudBlazor.Data.csproj"

# MauiMudBlazor.Features.Notes -> Shared, Data
Write-Host "Adding reference: Notes -> Shared"
dotnet add "$RepoRoot\MauiMudBlazor.Features.Notes\MauiMudBlazor.Features.Notes.csproj" reference "$RepoRoot\MauiMudBlazor.Shared\MauiMudBlazor.Shared.csproj"
Write-Host "Adding reference: Notes -> Data"
dotnet add "$RepoRoot\MauiMudBlazor.Features.Notes\MauiMudBlazor.Features.Notes.csproj" reference "$RepoRoot\MauiMudBlazor.Data\MauiMudBlazor.Data.csproj"

# MauiMudBlazor.Features.Todos -> Shared, Data
Write-Host "Adding reference: Todos -> Shared"
dotnet add "$RepoRoot\MauiMudBlazor.Features.Todos\MauiMudBlazor.Features.Todos.csproj" reference "$RepoRoot\MauiMudBlazor.Shared\MauiMudBlazor.Shared.csproj"
Write-Host "Adding reference: Todos -> Data"
dotnet add "$RepoRoot\MauiMudBlazor.Features.Todos\MauiMudBlazor.Features.Todos.csproj" reference "$RepoRoot\MauiMudBlazor.Data\MauiMudBlazor.Data.csproj"

# MauiMudBlazor.Features.Settings -> Shared, Data
Write-Host "Adding reference: Settings -> Shared"
dotnet add "$RepoRoot\MauiMudBlazor.Features.Settings\MauiMudBlazor.Features.Settings.csproj" reference "$RepoRoot\MauiMudBlazor.Shared\MauiMudBlazor.Shared.csproj"
Write-Host "Adding reference: Settings -> Data"
dotnet add "$RepoRoot\MauiMudBlazor.Features.Settings\MauiMudBlazor.Features.Settings.csproj" reference "$RepoRoot\MauiMudBlazor.Data\MauiMudBlazor.Data.csproj"

# MauiMudBlazor.Features.Test -> Shared (optional)
Write-Host "Adding reference: Test -> Shared"
dotnet add "$RepoRoot\MauiMudBlazor.Features.Test\MauiMudBlazor.Features.Test.csproj" reference "$RepoRoot\MauiMudBlazor.Shared\MauiMudBlazor.Shared.csproj"

# MauiMudBlazor (main) -> All projects
Write-Host "Adding reference: Main -> Shared"
dotnet add "$RepoRoot\MauiMudBlazor\MauiMudBlazor.csproj" reference "$RepoRoot\MauiMudBlazor.Shared\MauiMudBlazor.Shared.csproj"
Write-Host "Adding reference: Main -> Data"
dotnet add "$RepoRoot\MauiMudBlazor\MauiMudBlazor.csproj" reference "$RepoRoot\MauiMudBlazor.Data\MauiMudBlazor.Data.csproj"
Write-Host "Adding reference: Main -> Services"
dotnet add "$RepoRoot\MauiMudBlazor\MauiMudBlazor.csproj" reference "$RepoRoot\MauiMudBlazor.Services\MauiMudBlazor.Services.csproj"
Write-Host "Adding reference: Main -> Calendar"
dotnet add "$RepoRoot\MauiMudBlazor\MauiMudBlazor.csproj" reference "$RepoRoot\MauiMudBlazor.Features.Calendar\MauiMudBlazor.Features.Calendar.csproj"
Write-Host "Adding reference: Main -> Notes"
dotnet add "$RepoRoot\MauiMudBlazor\MauiMudBlazor.csproj" reference "$RepoRoot\MauiMudBlazor.Features.Notes\MauiMudBlazor.Features.Notes.csproj"
Write-Host "Adding reference: Main -> Todos"
dotnet add "$RepoRoot\MauiMudBlazor\MauiMudBlazor.csproj" reference "$RepoRoot\MauiMudBlazor.Features.Todos\MauiMudBlazor.Features.Todos.csproj"
Write-Host "Adding reference: Main -> Settings"
dotnet add "$RepoRoot\MauiMudBlazor\MauiMudBlazor.csproj" reference "$RepoRoot\MauiMudBlazor.Features.Settings\MauiMudBlazor.Features.Settings.csproj"
Write-Host "Adding reference: Main -> Test"
dotnet add "$RepoRoot\MauiMudBlazor\MauiMudBlazor.csproj" reference "$RepoRoot\MauiMudBlazor.Features.Test\MauiMudBlazor.Features.Test.csproj"

Write-Host "All project references added successfully."
