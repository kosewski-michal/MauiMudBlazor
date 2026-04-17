# Playwright tests

The suite has **67 tests in 23 classes**. The same scenarios can run against
native MAUI/WebView2 or the Web host with headed/headless Chromium.

Mobile portfolio screenshots (430×844): filter `MainPagesMobileScreenshotTests`, or
run `.\scripts\testing\Export-MobileScreenshots.ps1` — the script starts an isolated
web host, writes PNGs to `docs/screenshots/`, then tears the host down.

## Preparation

```powershell
dotnet build MauiMudBlazor/MauiMudBlazor.App.csproj -f net10.0-windows10.0.19041.0 -c Debug
dotnet build MauiMudBlazor.PlaywrightTests/MauiMudBlazor.PlaywrightTests.csproj -c Debug
```

## Run modes

### MAUI / WebView2 (default)

The test launches the MAUI app, connects to WebView2 via CDP, and uses a
temporary database. Do not set `PLAYWRIGHT_TARGET`, or set it to `maui`.

```powershell
dotnet test MauiMudBlazor.PlaywrightTests/MauiMudBlazor.PlaywrightTests.csproj -c Debug

# Test with a visible window and slower actions
dotnet test MauiMudBlazor.PlaywrightTests/MauiMudBlazor.PlaywrightTests.csproj -c Debug `
  --filter "FullyQualifiedName~ReminderSelectorTests.Step02" `
  -e PLAYWRIGHT_FULLSCREEN=1
```

### Single headed MAUI test (Windows)

This mode launches the native `MauiMudBlazor.App.exe` in a visible Windows
window; Playwright drives the embedded WebView2 via CDP. It does not start
Chromium or the `http://localhost:5262` host; `PLAYWRIGHT_HEADLESS` does not
control the MAUI app.

Requirements: Windows with an active desktop session, WebView2 Runtime
installed, and the repository root as the current PowerShell directory. Build
the app and test project first:

```powershell
dotnet build MauiMudBlazor\MauiMudBlazor.App.csproj `
  -f net10.0-windows10.0.19041.0 -c Debug
dotnet build MauiMudBlazor.PlaywrightTests\MauiMudBlazor.PlaywrightTests.csproj `
  -c Debug
```

List fully qualified test names without running them:

```powershell
dotnet test MauiMudBlazor.PlaywrightTests\MauiMudBlazor.PlaywrightTests.csproj `
  -c Debug --list-tests
```

Run one test through the diagnostics runner with a unique fragment of the
fully qualified name. The runner prints the match count; for a single check
it should be `1`.

```powershell
.\scripts\testing\Invoke-PlaywrightDiagnostics.ps1 `
  -Target maui `
  -Filter 'MauiMudBlazor.PlaywrightTests.Tests.Views.Tags.TagColorsEntryTests.Step01_NavigateToTagColorsPage' `
  -Fullscreen `
  -SlowMo 250
```

`-Target maui` sets the native target and runs tests one by one in separate
`dotnet test` processes. The MAUI window is visible regardless of `-Fullscreen`;
that option maximizes the window. `-SlowMo` pauses between actions so the UI is
easier to watch. Replace `-Filter` with another test's full name.
You can filter by class or view, but then every match runs sequentially; use an
exact name to investigate a single case.

### Full suite (66 tests) in one headed MAUI window

Use the dedicated script from the repository root:

```powershell
.\scripts\testing\Invoke-PlaywrightMauiFullSuite.ps1
```

The script builds the app and test project, then runs all tests with one
`dotnet test` invocation. A shared xUnit collection keeps one fixture, app
process, and native Windows/WebView2 window for the whole suite.
An active desktop session is required; do not start the web host or Chromium,
and do not close or interact with the window during the run. Each test uses
the same test database for that run.

By default the window is maximized and actions are slowed by 150 ms. Override
with e.g.:

```powershell
.\scripts\testing\Invoke-PlaywrightMauiFullSuite.ps1 -SlowMo 0
```

Suite results and TRX are written under a new folder
`MauiMudBlazor.PlaywrightTests\artifacts\diagnostics\<run-id>\`.

In a full run the fixture creates one temporary data directory
(`PLAYWRIGHT_APP_DATA_DIR`) shared by tests in that suite. It does not use the
shared `MauiMudBlazor.Web\App_Data\app.db`, so you do not need to clear the web
database. The single-test diagnostics runner uses a separate process and data
directory per test; on failure it saves TRX, console log, screenshot, page HTML,
and context under `artifacts/diagnostics/`.
Playwright trace is not available for WebView2 attached via CDP.

### Web (Chromium)

Before running, start the web host (default `http://localhost:5262/`). By default
Playwright opens a visible Chromium window; set `PLAYWRIGHT_HEADLESS=1` to run
without a window. Results stay in the VS Code terminal. Headed mode does not use
the VS Code Browser panel.
The web host uses a shared database, so tests may create and delete records
visible in the app.

```powershell
# Safe smoke — walk pages and save screenshots
dotnet test MauiMudBlazor.PlaywrightTests/MauiMudBlazor.PlaywrightTests.csproj -c Debug `
  --filter "FullyQualifiedName~MainPages_ProduceScreenshots" `
  -e PLAYWRIGHT_TARGET=web

# Single web view scenario
dotnet test MauiMudBlazor.PlaywrightTests/MauiMudBlazor.PlaywrightTests.csproj -c Debug `
  --filter "FullyQualifiedName~MapPage_LoadsWithoutBlazorError" `
  -e PLAYWRIGHT_TARGET=web

# Test without a browser window
dotnet test MauiMudBlazor.PlaywrightTests/MauiMudBlazor.PlaywrightTests.csproj -c Debug `
  --filter "FullyQualifiedName~MapPage_LoadsWithoutBlazorError" `
  -e PLAYWRIGHT_TARGET=web `
  -e PLAYWRIGHT_HEADLESS=1
```

Override the URL with `PLAYWRIGHT_WEB_BASE_URL`. The web target runs Chromium
headed; default slow-mo is 150 ms per action.
Set `PLAYWRIGHT_SLOW_MO=0` to disable it, or pass another value in ms.

### Full Web headless suite

To run the entire suite against the Web host in one test process without a
visible Chromium window:

```powershell
.\scripts\testing\Invoke-PlaywrightWebHeadlessSuite.ps1
```

The script builds the Web host and tests, starts its own host on a free port
`http://localhost:<port>/`, and runs tests in headless Chromium. This is a
separate target from native MAUI/WebView2; it does not guarantee shorter runtime.
The value is a repeatable single-pass Web run on an isolated database, without
touching a running host or `MauiMudBlazor.Web\App_Data\app.db`. After the run the
script stops only its host process and deletes the per-run database.

The runner sets `PLAYWRIGHT_SUPPRESS_SNACKBARS=1` so snackbars are not rendered
in that run; tests assert UI state, not messages. Other app behavior is unchanged;
local notifications are not supported by the Web host. Optional `-NoBuild` skips
compilation if projects are already built; `-Filter` runs a subset;
`-StartupTimeoutSeconds` sets the host wait limit. TRX, operation log, host logs,
and separate timings for build, host start, and tests go to
`MauiMudBlazor.PlaywrightTests\artifacts\diagnostics\web-headless-<id>\`.

Reported duration is informational, with no sub-minute target. The report shows
build, host start, and test execution separately.

### Clearing the shared web database

Web tests use the shared file `MauiMudBlazor.Web/App_Data/app.db`.
Stop the host before clearing. The script deletes the database and its WAL/SHM
files; on next start the host recreates the schema and built-in tags from
migrations. `app_settings.json` is left unchanged. By default the script asks you
to type `CLEAR`; `-Force` skips only the confirmation, not the active-host check.

```powershell
.\scripts\testing\Clear-PlaywrightDatabase.ps1

# For a host on another port or data directory
.\scripts\testing\Clear-PlaywrightDatabase.ps1 `
  -DatabasePath 'D:\MauiMudBlazorData\app.db' `
  -WebPort 7225
```

### Operation timing and result report

Test operations write JSONL under `artifacts/reports/operations_*.jsonl`.
Each entry includes the test, operation, target, status (`passed`/`failed`),
duration in ms, and exception type/message on failure. Set the same file via
`PLAYWRIGHT_OPERATION_LOG_PATH` to merge several runs into one report.
`--logger "trx;LogFileName=..."` writes a separate xUnit result per test.

```powershell
dotnet test MauiMudBlazor.PlaywrightTests/MauiMudBlazor.PlaywrightTests.csproj -c Debug --no-build `
  --filter "FullyQualifiedName~CalendarEntryTests.Step01_AddCalendarEvent" `
  --logger "trx;LogFileName=CalendarEntry-Step01.trx" `
  -e PLAYWRIGHT_TARGET=web `
  -e PLAYWRIGHT_OPERATION_LOG_PATH=MauiMudBlazor.PlaywrightTests/artifacts/reports/calendar-operations.jsonl
```

### Timeout diagnostics

The script runs matching tests one by one. For failures it keeps TRX, console
log, final-state screenshot, page HTML, context (test name, URL, title, page
text, viewport), and Playwright trace with actions, DOM snapshots, and
screenshots. TRX and `summary.csv` include the exception message and source
location when the runner provides them.
Passing tests leave no screenshots or traces.

Start the web host and pass a test or class name fragment:

```powershell
.\scripts\testing\Invoke-PlaywrightDiagnostics.ps1 -Filter 'NotesEditTests.Step02_EditNoteContent'
.\scripts\testing\Invoke-PlaywrightDiagnostics.ps1 -Filter 'NotesEditTests' -Headed
```

Diagnostics default to headless. Each run creates a separate folder under
`MauiMudBlazor.PlaywrightTests/artifacts/diagnostics/`.

### Video recording

```powershell
dotnet test MauiMudBlazor.PlaywrightTests/MauiMudBlazor.PlaywrightTests.csproj -c Debug `
  -e PLAYWRIGHT_RECORD_VIDEO=1
```

Video is saved under `MauiMudBlazor.PlaywrightTests/artifacts/videos/`.
Requires Playwright Chromium (`playwright.ps1 install chromium`).

---

## Setup

## Run — Full Suite

```powershell
# Full suite (66 tests)
dotnet test MauiMudBlazor.PlaywrightTests/MauiMudBlazor.PlaywrightTests.csproj -c Debug --no-build

# Verbose output
dotnet test MauiMudBlazor.PlaywrightTests/MauiMudBlazor.PlaywrightTests.csproj -c Debug --no-build -v normal

# Safer production run (skip flaky)
dotnet test MauiMudBlazor.PlaywrightTests/MauiMudBlazor.PlaywrightTests.csproj -c Debug --no-build `
  --filter "FullyQualifiedName!=NoteWithTagTests.Step01"
```

---

## Run — By Mode

```powershell
# Step — fast iteration (~41 tests)
dotnet test MauiMudBlazor.PlaywrightTests/MauiMudBlazor.PlaywrightTests.csproj -c Debug --no-build `
  --filter "Trait=Scenario-Step"

# Full — end-to-end (~19 tests)
dotnet test MauiMudBlazor.PlaywrightTests/MauiMudBlazor.PlaywrightTests.csproj -c Debug --no-build `
  --filter "Trait=Scenario-Full"

# Screenshot — capture (~5 tests)
dotnet test MauiMudBlazor.PlaywrightTests/MauiMudBlazor.PlaywrightTests.csproj -c Debug --no-build `
  --filter "Trait=Scenario-Screenshot"
```

---

## Run — By Feature

```powershell
# Reminders (3 tests)
dotnet test MauiMudBlazor.PlaywrightTests/MauiMudBlazor.PlaywrightTests.csproj -c Debug --no-build `
  --filter "FullyQualifiedName~ReminderSelectorTests"

# Calendar (20 tests)
dotnet test MauiMudBlazor.PlaywrightTests/MauiMudBlazor.PlaywrightTests.csproj -c Debug --no-build `
  --filter "FullyQualifiedName~CalendarEntryTests|FullyQualifiedName~ReminderSelectorTests|FullyQualifiedName~CalendarViewTests|FullyQualifiedName~CalendarEventEditTests|FullyQualifiedName~CalendarFilterTests"

# Notes (16 tests)
dotnet test MauiMudBlazor.PlaywrightTests/MauiMudBlazor.PlaywrightTests.csproj -c Debug --no-build `
  --filter "FullyQualifiedName~NotesEntryTests|FullyQualifiedName~NotesEditTests|FullyQualifiedName~NotesDeletedFlowTests|FullyQualifiedName~NoteWithTagTests|FullyQualifiedName~NotesPinTests"

# Tags (7 tests)
dotnet test MauiMudBlazor.PlaywrightTests/MauiMudBlazor.PlaywrightTests.csproj -c Debug --no-build `
  --filter "FullyQualifiedName~TagColorsEntryTests|FullyQualifiedName~NoteWithTagTests"

# Todo (6 tests)
dotnet test MauiMudBlazor.PlaywrightTests/MauiMudBlazor.PlaywrightTests.csproj -c Debug --no-build `
  --filter "FullyQualifiedName~TodoEntryTests|FullyQualifiedName~TodoEditTests"

# Micro Habits (3 tests)
dotnet test MauiMudBlazor.PlaywrightTests/MauiMudBlazor.PlaywrightTests.csproj -c Debug --no-build `
  --filter "FullyQualifiedName~MicroHabitEntryTests"

# Dashboard & Navigation (4 tests)
dotnet test MauiMudBlazor.PlaywrightTests/MauiMudBlazor.PlaywrightTests.csproj -c Debug --no-build `
  --filter "FullyQualifiedName~DashboardNavigationTests"
```

---

## Run — Single Test

```powershell
# One test
dotnet test MauiMudBlazor.PlaywrightTests/MauiMudBlazor.PlaywrightTests.csproj -c Debug --no-build `
  --filter "FullyQualifiedName~ReminderSelectorTests.Step03_EditEventAndVerifyRemindersPreserved"

# Class
dotnet test MauiMudBlazor.PlaywrightTests/MauiMudBlazor.PlaywrightTests.csproj -c Debug --no-build `
  --filter "FullyQualifiedName~NoteWithTagTests"
```

---

## Run — Custom Filters

```powershell
# Feature trait
dotnet test MauiMudBlazor.PlaywrightTests/MauiMudBlazor.PlaywrightTests.csproj -c Debug --no-build `
  --filter "Trait=Feature-Reminders"

# Scenario trait
dotnet test MauiMudBlazor.PlaywrightTests/MauiMudBlazor.PlaywrightTests.csproj -c Debug --no-build `
  --filter "Trait=Scenario-Step"

# Combination
dotnet test MauiMudBlazor.PlaywrightTests/MauiMudBlazor.PlaywrightTests.csproj -c Debug --no-build `
  --filter "FullyQualifiedName~ReminderSelectorTests AND Trait=Scenario-Full"
```

---

## Architecture

| Item | Location |
|------|----------|
| Fixture | [`PlaywrightAppFixture.cs`](../../MauiMudBlazor.PlaywrightTests/Fixtures/PlaywrightAppFixture.cs) |
| Collection and base class | [`PlaywrightTestBase.cs`](../../MauiMudBlazor.PlaywrightTests/Tests/PlaywrightTestBase.cs) |
| Settings | [`PlaywrightTestSettings.cs`](../../MauiMudBlazor.PlaywrightTests/Support/Infrastructure/PlaywrightTestSettings.cs) |
| Test data | [`PlaywrightTestData.cs`](../../MauiMudBlazor.PlaywrightTests/Support/Infrastructure/PlaywrightTestData.cs) |
| Scenarios | [`Support/Features/`](../../MauiMudBlazor.PlaywrightTests/Support/Features/) |
| Helpers | [`Support/`](../../MauiMudBlazor.PlaywrightTests/Support/) |
| Screenshots | `artifacts/screenshots/` |

---

## Test layout

Tests are grouped by view; navigation and screenshots have separate categories.
In total the suite has 22 test classes.

```text
Tests/
  Views/
    Calendar/
    DailyPlan/
    Dashboard/
    Map/
    MicroHabits/
    Notes/
    Settings/
    Summary/
    Tags/
    Todo/
    UpcomingEvents/
  Navigation/
    DashboardNavigationTests.cs
  Screenshots/
    MainPagesScreenshotTests.cs
```

Most classes follow: **Step01** (smoke) + **Step02** (flow) + **Step03** (full/screenshot).

| Trait | Type | Description |
|-------|------|-------------|
| `Scenario-Step` | Step01, Step02 | Fast, single actions |
| `Scenario-Full` | Step03+ | End-to-end flow |
| `Scenario-Screenshot` | Step03+ | Capture + verify |

---

## Test Step Banner

Red banner in the corner (bottom-right, z-index 9999) shows the current test.

| File | Role |
|------|------|
| [`TestBannerStateService.cs`](../../MauiMudBlazor.Shared/Services/Implementations/TestBannerStateService.cs) | Test state |
| [`TestStepBanner.razor`](../../MauiMudBlazor.Shared/Components/TestStepBanner.razor) | Component |
| [`test-step-banner.js`](../../MauiMudBlazor/wwwroot/js/test-step-banner.js) | JS interop |
| [`TestBannerHelper.cs`](../../MauiMudBlazor.PlaywrightTests/Support/Infrastructure/TestBannerHelper.cs) | Test helpers |

---

## Selectors (`data-testid`)

| testid | Component |
|--------|-----------|
| `notes-add-note` | Add note |
| `note-delete` | Delete note |
| `note-edit` | Edit note |
| `notes-deleted-menu-item` | Menu — trash |
| `tag-colors-add-tag` | Add tag |
| `tag-colors-chip` | Tag chip |
| `calendar-add-event` | Add event |
| `calendar-event-delete` | Delete event |
| `calendar-view-month` | View — month |
| `calendar-view-week` | View — week |
| `todo-add-task` | Add task |
| `todo-edit` | Edit task |
| `micro-habit-add` | Add habit |

---

## Known Issues

- **NoteWithTagTests.Step01** — flaky, timeout on chip
- Tests that depend on today's date (calendar)
- WebView may close during a long hang → `TargetClosedException`

---

## References

- [DEVELOPMENT.md](../DEVELOPMENT.md#playwright-tests-screenshots-windows)
- [Support/Features/](../../MauiMudBlazor.PlaywrightTests/Support/Features/)
- [AddEntryDialogActions.cs](../../MauiMudBlazor.PlaywrightTests/Support/Features/Shared/AddEntryDialogActions.cs)

---

## Debugging — Step Timing Logs

Each test automatically logs timing for every action. Logs are written under `%TEMP%\mauimudblazor-tests\`.

### Log format

```
[HH:mm:ss.fff] [START] Action name
[HH:mm:ss.fff] [END] Action name - 1234ms
```

**Symbols:**
- ⚠️ — action took > 5 seconds
- 🔴 — action took > 10 seconds

### Finding bottlenecks

After running tests, open the newest log:

```powershell
# PowerShell — latest log
Get-ChildItem $env:TEMP\mauimudblazor-tests\* | Sort-Object LastWriteTime -Descending | Select-Object -First 1 | Get-Content

# Find slow actions (> 5s)
Get-Content $env:TEMP\mauimudblazor-tests\test_steps_*.log | Select-String "⚠️|🔴"
```

### Sample log

```
[14:17:59.447] [START] CalendarEntryTests: Step01: Adding calendar event
[14:17:59.521] [START] Navigating to /calendar
[14:17:59.608] [START] Clicking nav link: Kalendarz
[14:17:59.626] [END] Nav link clicked: Kalendarz - 18ms
[14:18:00.747] [END] Entry added - 1226ms
[14:18:00.859] [END] Entry visible - 111ms
```

**Analysis:**
- Navigate to calendar: 18ms ✅
- Add entry: 1226ms ⚠️ (check dialog)
- Visibility check: 111ms ✅
