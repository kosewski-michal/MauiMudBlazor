# AI guide — MauiMudBlazor

Orientation for AI assistants working in this repo.  
Human-facing product overview: [README.md](README.md). Deeper ops docs: [docs/README.md](docs/README.md).

## Quick facts

- App title: **Misja Ogarnij Życie** · `ApplicationId`: `com.kosewskim.misjaogarnijzycie`
- Stack: .NET 10 MAUI Blazor Hybrid + MudBlazor; shared UI; local SQLite via EF Core
- Hosts: MAUI (`MauiMudBlazor/`) and Blazor web (`MauiMudBlazor.Web/`) share `MauiMudBlazor.UI/`
- UI language: **Polish (default) + English** via Settings → Language (`AppLabels` / `AppUiLanguage`) · code identifiers / file names / comments: **English**
- Encoding: UTF-8 without BOM (see `.editorconfig`)

## Default: how to run and verify

After shared UI / feature / logic changes, use the **web host with hot reload** — do **not** build or launch Windows MAUI by default.

```powershell
.\scripts\run-blazor-web.ps1
# → http://localhost:5262
```

| Need | Command / doc |
|------|----------------|
| Web (default) | `.\scripts\run-blazor-web.ps1` |
| Windows MAUI | only if native Windows behavior or user asks — [docs/DEVELOPMENT.md](docs/DEVELOPMENT.md) |
| Android APK | `.\scripts\build-android.ps1` — [docs/ANDROID.md](docs/ANDROID.md) |
| EF migration | `dotnet ef migrations add Name --project MauiMudBlazor.Data/MauiMudBlazor.Data.csproj --output-dir Migrations` |
| Unit tests | `dotnet test MauiMudBlazor.Features.Calendar.Tests` / `...Map.Tests` |
| Playwright E2E | [docs/testing/PLAYWRIGHT_TESTS.md](docs/testing/PLAYWRIGHT_TESTS.md) |

Web host DB: `MauiMudBlazor.Web/App_Data` (local, gitignored). No auth — trusted/dev only.

## Where things live

```text
MauiMudBlazor/              MAUI host — MauiProgram.cs, MainPage.xaml, Routes.razor
MauiMudBlazor.UI/           Shared layout, NavMenu, AppRoutes, service registration
MauiMudBlazor.Web/          Blazor Server host
MauiMudBlazor.Data/         EF Core, AppDbContext, repositories, Migrations/
MauiMudBlazor.Shared/       Labels, shared components (e.g. DevWatermark, tags)
MauiMudBlazor.Services/     Cross-cutting services (e.g. AppSettingsService)
MauiMudBlazor.Features.*/   Feature modules — Pages/, Components/, Dialogs/
MauiMudBlazor.PlaywrightTests/
scripts/                    run-blazor-web, build-android, testing helpers
docs/                       Detailed how-tos (not the product README)
map-import/                 Local only — gitignored private map data
```

### Feature → project / route (see `NavMenu.razor`)

| Area | Project | Typical routes |
|------|---------|----------------|
| Calendar, daily plan, upcoming | `Features.Calendar` | `/`, `daily-plan`, `upcoming-events` |
| Todo, micro-habits | `Features.Todos` | `todo`, `micro-habits` |
| Notes | `Features.Notes` | `notes` |
| Tag colors | `Features.Settings` | `notes/tag-colors` |
| Map (WIP) | `Features.Map` | `map` |
| Dashboard / Summary / Astronomy | matching `Features.*` | `dashboard`, `summary`, `sun-moon` |
| Settings | `Features.Settings` | `settings` |

### Startup wiring

- MAUI DI: `MauiMudBlazor/MauiProgram.cs`
- Shared DI (EF, features, MudBlazor): `MauiMudBlazor.UI/ServiceCollectionExtensions.cs`
- Router: `MauiMudBlazor.UI/AppRoutes.razor` (MAUI wraps via `Routes.razor`)
- Shell: `MauiMudBlazor.UI/MainLayout.razor` + `NavMenu.razor`

`ComponentsTemplates/` = offline MudBlazor samples; **not** in the app csproj. Catalog: [docs/TEMPLATES_AND_COMMITS.md](docs/TEMPLATES_AND_COMMITS.md).

## Conventions (do this)

**MudBlazor (MUD0002)**

- `MudTable`: use `Filter`, not `QuickFilter`
- Icon tooltips: wrap `MudIconButton` in `MudTooltip` (no `Title` / `TooltipText` on the button)

**UI / components**

- Prefer MudBlazor patterns; dialogs via `IDialogService`
- Keep layouts usable on narrow/phone screens
- New UI pieces: add `<DevWatermark Name="ComponentName" />` when other screens already use it
- Dev mode (Settings → tryb developerski): shows screen name in app bar + watermarks

**Commits**

- Imperative, lowercase summary, no trailing period; **no** Conventional Commits prefixes (`feat:`, `fix:`, …)
- Examples: [docs/TEMPLATES_AND_COMMITS.md](docs/TEMPLATES_AND_COMMITS.md)

**Do not**

- Put product marketing or privacy pitch here — that belongs in README
- Default to Windows MAUI or Android builds for ordinary UI work
- Commit `map-import/` or local DBs (`app.db`, `App_Data`)

## Docs map

| Doc | Use when |
|-----|----------|
| [README.md](README.md) | Product / CV overview for humans |
| [docs/DEVELOPMENT.md](docs/DEVELOPMENT.md) | Web/Windows run, SQLite, Playwright shortcuts |
| [docs/ANDROID.md](docs/ANDROID.md) | APK build & install |
| [docs/testing/PLAYWRIGHT_TESTS.md](docs/testing/PLAYWRIGHT_TESTS.md) | E2E filters & modes |
| [`.cursor/rules/MauiMudBlazor.mdc`](.cursor/rules/MauiMudBlazor.mdc) | Always-on Cursor rules (mirrors this file) |
