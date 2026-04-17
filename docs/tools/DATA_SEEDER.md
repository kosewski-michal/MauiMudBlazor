# DataSeeder

From the repository root:

```powershell
dotnet run --project DataSeeder
```

Default mode is **sample**: curated data for the **current calendar month**
(events, notes, todos, micro-habits) with tags matched to content.

```powershell
# Sample seed into the web host App_Data database
dotnet run --project DataSeeder -- --Mode=sample --ClearExisting=true --DatabasePath=MauiMudBlazor.Web\App_Data\app.db

# Bulk random generator
dotnet run --project DataSeeder -- --Mode=random --ClearExisting=true
```

The seeder loads `appsettings.json` from the application output directory (the
project copies the file), so running does not depend on the current PowerShell
directory. Command-line arguments override JSON settings.

With `ClearExisting: true`, existing events, notes, tasks, and micro-habits are
removed before sample data is added (default tag catalogue from migrations is kept).

`Export-MobileScreenshots.ps1` runs the sample seed against its isolated DB
before capturing screenshots.
