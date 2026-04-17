# Step 12: Add new projects to the solution
# One-off historical migration helper. Prefer paths relative to this repo.
$RepoRoot = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
$solutionFile = "$RepoRoot\MauiMudBlazor.sln"

Write-Host "Adding new projects to solution..."

# Add all new projects to solution
Write-Host "Adding MauiMudBlazor.Shared to solution..."
dotnet sln $solutionFile add "$RepoRoot\MauiMudBlazor.Shared\MauiMudBlazor.Shared.csproj"

Write-Host "Adding MauiMudBlazor.Data to solution..."
dotnet sln $solutionFile add "$RepoRoot\MauiMudBlazor.Data\MauiMudBlazor.Data.csproj"

Write-Host "Adding MauiMudBlazor.Services to solution..."
dotnet sln $solutionFile add "$RepoRoot\MauiMudBlazor.Services\MauiMudBlazor.Services.csproj"

Write-Host "Adding MauiMudBlazor.Features.Calendar to solution..."
dotnet sln $solutionFile add "$RepoRoot\MauiMudBlazor.Features.Calendar\MauiMudBlazor.Features.Calendar.csproj"

Write-Host "Adding MauiMudBlazor.Features.Notes to solution..."
dotnet sln $solutionFile add "$RepoRoot\MauiMudBlazor.Features.Notes\MauiMudBlazor.Features.Notes.csproj"

Write-Host "Adding MauiMudBlazor.Features.Todos to solution..."
dotnet sln $solutionFile add "$RepoRoot\MauiMudBlazor.Features.Todos\MauiMudBlazor.Features.Todos.csproj"

Write-Host "Adding MauiMudBlazor.Features.Settings to solution..."
dotnet sln $solutionFile add "$RepoRoot\MauiMudBlazor.Features.Settings\MauiMudBlazor.Features.Settings.csproj"

Write-Host "Adding MauiMudBlazor.Features.Test to solution..."
dotnet sln $solutionFile add "$RepoRoot\MauiMudBlazor.Features.Test\MauiMudBlazor.Features.Test.csproj"

Write-Host "All projects added to solution successfully."
