# DEVELOPMENT.md

Operational developer notes — running, deploying, known warnings.

## Default development — Blazor Web with hot reload

For day-to-day work, run the web host. `dotnet watch` refreshes changed
components and applies hot reload when the change is supported:

```powershell
.\scripts\run-blazor-web.ps1
```

Equivalent command without the script:

```powershell
dotnet watch run --project MauiMudBlazor.Web\MauiMudBlazor.Web.csproj --launch-profile http
```

The `http` profile serves the app at **http://localhost:5262**.
Stop the host with `Ctrl+C`.

## Running — Windows (optional)

Build and run the native MAUI Windows app only when a change requires
Windows-specific behavior verification.

The project uses `WindowsPackageType=None` (unpackaged mode), which lets you run
the app directly from the CLI without MSIX packaging or a system-wide Windows App SDK install.

```powershell
# Build
dotnet build MauiMudBlazor\MauiMudBlazor.App.csproj -f net10.0-windows10.0.19041.0 -c Debug

# Alternatively: script from the scripts folder
.\scripts\build-windows-only.ps1

# Run (--no-launch-profile skips the MSIX profile in launchSettings.json)
dotnet run --project MauiMudBlazor\MauiMudBlazor.App.csproj -f net10.0-windows10.0.19041.0 --no-launch-profile
```

Or from Visual Studio: open `MauiMudBlazor.sln`, select **Windows Machine**, and press F5.

> Without `WindowsPackageType=None` (packaged mode), `dotnet run` on Windows fails with `REGDB_E_CLASSNOTREG (0x80040154)` if Windows App SDK is not installed system-wide.

## Android

Requirements, APK build, and device install are covered in the separate
[Android guide](ANDROID.md).

## SQLite database (`app.db`)

The local database file lives in the app data directory (`FileSystem.AppDataDirectory`), file name: **`app.db`** (older builds may have used `todo.db` without EF migrations — old data is not migrated automatically; to recover todos, copy the file manually or delete `app.db` to start fresh).

On app startup, **`Database.MigrateAsync()`** runs: migrations from `MauiMudBlazor.Data/Migrations` are applied automatically (`__EFMigrationsHistory` table).

### New EF migration (CLI)

`AppDbContext` and migrations live in `MauiMudBlazor.Data`, which targets `net10.0`:

```powershell
dotnet ef migrations add MigrationName --project MauiMudBlazor.Data/MauiMudBlazor.Data.csproj --output-dir Migrations
```

Design-time factory: `MauiMudBlazor.Data/Db/AppDbContextFactory.cs` (SQLite path only for `dotnet ef`; may create `maui_design_time.db` — already covered by `.gitignore`).

Optionally install the global EF tool (version close to the EF packages in `.csproj`):

```bash
dotnet tool install --global dotnet-ef
```

## Blazor web host

The host started with `dotnet watch` is the default development method. To run
without hot reload:

```powershell
dotnet run --project MauiMudBlazor.Web\MauiMudBlazor.Web.csproj --launch-profile http
```

The `http` profile serves the app at **http://localhost:5262**.
Alternatively, the `https` profile serves it at **https://localhost:7225**:

```powershell
dotnet run --project MauiMudBlazor.Web\MauiMudBlazor.Web.csproj --launch-profile https
```

The web host migrates the database on startup and by default stores `app.db` and `app_settings.json` under `MauiMudBlazor.Web/App_Data`. That is local, mutable host state and is not tracked by Git. You can change the directory with `AppDataDirectory`, e.g.:

```powershell
$env:AppDataDirectory = "D:\MauiMudBlazorData"
dotnet run --project MauiMudBlazor.Web\MauiMudBlazor.Web.csproj --launch-profile http
```

Web mode shares one SQLite database and settings among all visitors. There is no login or user separation — the host is intended for a private/trusted environment; do not expose it to the public Internet without authentication and access control. Sound, local notifications, and folder picking for map operations remain native MAUI features and are unavailable on the web. Data/settings import and export use the browser file picker / download.

## Playwright tests (screenshots, Windows)

The [`MauiMudBlazor.PlaywrightTests/`](../MauiMudBlazor.PlaywrightTests/) project runs the same scenarios in two modes: by default against the native MAUI app (WebView2 via CDP, temporary database), or in visible Chromium attached to the web host at `http://localhost:5262/` (`PLAYWRIGHT_TARGET=web`, shared test database). Screenshots of main pages go to `MauiMudBlazor.PlaywrightTests/artifacts/screenshots/`.

How to run, filters, and `data-testid` selectors are in the
[Playwright test documentation](testing/PLAYWRIGHT_TESTS.md).

**MAUI mode requirements:** Windows, WebView2 Runtime, GUI session. The `web` mode needs a running Blazor Web host.

**One-time — install Playwright browsers:**

```powershell
dotnet build MauiMudBlazor.PlaywrightTests/MauiMudBlazor.PlaywrightTests.csproj
powershell -NoProfile -ExecutionPolicy Bypass -File MauiMudBlazor.PlaywrightTests/bin/Debug/net10.0-windows10.0.19041.0/playwright.ps1 install chromium
```

**Run tests:**

```powershell
dotnet build MauiMudBlazor/MauiMudBlazor.App.csproj -f net10.0-windows10.0.19041.0 -c Debug
dotnet test MauiMudBlazor.PlaywrightTests/MauiMudBlazor.PlaywrightTests.csproj
```

**Visible web test in Chromium:**

```powershell
dotnet test MauiMudBlazor.PlaywrightTests/MauiMudBlazor.PlaywrightTests.csproj `
  --filter "FullyQualifiedName~MainPages_ProduceScreenshots" `
  -e PLAYWRIGHT_TARGET=web
```

In `web` mode, tests use the host database at `localhost:5262`; `PLAYWRIGHT_WEB_BASE_URL` can point elsewhere.

**Smoke (page screenshots only):**

```powershell
dotnet test MauiMudBlazor.PlaywrightTests/MauiMudBlazor.PlaywrightTests.csproj --filter "FullyQualifiedName~MainPages_ProduceScreenshots"
```

**Fast iteration — single scenario steps (recommended during development):**

```powershell
# one step, e.g. note edit
dotnet test MauiMudBlazor.PlaywrightTests/MauiMudBlazor.PlaywrightTests.csproj --filter "FullyQualifiedName~NotesEditTests.Step02"

# several classes — only Step01/Step02 (no Full_*)
dotnet test MauiMudBlazor.PlaywrightTests/MauiMudBlazor.PlaywrightTests.csproj --filter "FullyQualifiedName~Step01|FullyQualifiedName~Step02"
```

**Lifecycle tests (add / verify / delete):**

```powershell
dotnet test MauiMudBlazor.PlaywrightTests/MauiMudBlazor.PlaywrightTests.csproj --filter "FullyQualifiedName~EntryTests"
dotnet test MauiMudBlazor.PlaywrightTests/MauiMudBlazor.PlaywrightTests.csproj --filter "FullyQualifiedName~NotesDeletedFlowTests"
dotnet test MauiMudBlazor.PlaywrightTests/MauiMudBlazor.PlaywrightTests.csproj --filter "FullyQualifiedName~NotesEditTests|DashboardNavigationTests|CalendarViewTests|TodoEditTests|SummaryPeriodTests|NoteWithTagTests"
```

**Single scenario steps or full flow:**

```powershell
# small steps only (Step01, Step02, …) — no Step03_Full_*
dotnet test MauiMudBlazor.PlaywrightTests/MauiMudBlazor.PlaywrightTests.csproj --filter "Trait=Scenario|Step"

# full scenarios only (Full_*)
dotnet test MauiMudBlazor.PlaywrightTests/MauiMudBlazor.PlaywrightTests.csproj --filter "Trait=Scenario|Full"

# e.g. tag colors — step with Add button
dotnet test MauiMudBlazor.PlaywrightTests/MauiMudBlazor.PlaywrightTests.csproj --filter "FullyQualifiedName~TagColorsEntryTests.Step03"
```

**Fullscreen preview with slow motion:**

```powershell
$env:PLAYWRIGHT_FULLSCREEN = "1"
$env:PLAYWRIGHT_SLOW_MO = "750"
dotnet test MauiMudBlazor.PlaywrightTests/MauiMudBlazor.PlaywrightTests.csproj --filter "FullyQualifiedName~EntryTests"
```

On test startup the app gets `PLAYWRIGHT_TEST=1` and an isolated data directory (`PLAYWRIGHT_APP_DATA_DIR` under `%TEMP%`), so screenshots and CRUD scenarios do not depend on the local `app.db`.

Default UI delays are minimal (50–75 ms) in
[`PlaywrightTestSettings.cs`](../MauiMudBlazor.PlaywrightTests/Support/Infrastructure/PlaywrightTestSettings.cs).
For slowed preview, set `PLAYWRIGHT_SLOW_MO` (e.g. `750`).

## Known compiler warnings (pre-existing)

Warnings present in the template, unrelated to our changes:

- `CS0618` in `App.xaml.cs` — obsolete `MainPage.set`
- `CS8602` in `MainLayout.razor.cs` — possible null dereference
