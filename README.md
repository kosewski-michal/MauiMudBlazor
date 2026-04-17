# Misja Ogarnij Życie

[![CI](https://github.com/kosewski-michal/MauiMudBlazor/actions/workflows/ci.yml/badge.svg)](https://github.com/kosewski-michal/MauiMudBlazor/actions/workflows/ci.yml)

Personal productivity app: calendar, daily planner, todo, notes, and habits — with **tag colors and pictograms**.  
Technical repository name: **MauiMudBlazor**.

User data (notes, events, todos, habits, map places) lives in a local **SQLite** database (`app.db`). There is **no account**, **no sync service**, and **no upload of your content** to an app backend. Optional network calls for weather, map tiles, and routing are listed under [Network and privacy](#network-and-privacy). On native platforms (Windows / Android), calendar reminders use **local notifications**.

## Features

- Calendar, upcoming events, and daily plan
- Todo lists and micro-habits
- Notes with tag colors and pictograms
- Dashboard, summaries, sun/moon helpers
- Local reminders / notifications (native hosts)
- **Map** — usable preview (see [Map status](#map-status))

## Screenshots

Mobile UI (430×844), dark theme, Polish default language. Regenerated with `.\scripts\testing\Export-MobileScreenshots.ps1`.

### Plan the day

| Calendar | Day details |
|:---:|:---:|
| <img src="docs/screenshots/mobile-dark-kalendarz.png" alt="Calendar month grid" width="200" /> | <img src="docs/screenshots/mobile-dark-kalendarz-dzien.png" alt="Selected day with entry details" width="200" /> |

| Daily plan | Upcoming |
|:---:|:---:|
| <img src="docs/screenshots/mobile-dark-plan-dnia.png" alt="Daily plan" width="200" /> | <img src="docs/screenshots/mobile-dark-nadchodzace-wydarzenia.png" alt="Upcoming events" width="200" /> |

### Tasks and notes

| Todo | Micro-habits | Notes |
|:---:|:---:|:---:|
| <img src="docs/screenshots/mobile-dark-lista-zadan.png" alt="Todo list" width="200" /> | <img src="docs/screenshots/mobile-dark-mikronawyki.png" alt="Micro-habits" width="200" /> | <img src="docs/screenshots/mobile-dark-notatki.png" alt="Notes" width="200" /> |

### Overview

| Dashboard | Summary | Sun & Moon |
|:---:|:---:|:---:|
| <img src="docs/screenshots/mobile-dark-pulpit.png" alt="Dashboard" width="200" /> | <img src="docs/screenshots/mobile-dark-podsumowanie.png" alt="Summary" width="200" /> | <img src="docs/screenshots/mobile-dark-informacje-o-dniu.png" alt="Sun and Moon" width="200" /> |

### Map and settings

| Map (WIP) | Tag list | Settings |
|:---:|:---:|:---:|
| <img src="docs/screenshots/mobile-dark-mapa.png" alt="Map" width="200" /> | <img src="docs/screenshots/mobile-dark-lista-tagow.png" alt="Tag list" width="200" /> | <img src="docs/screenshots/mobile-dark-ustawienia.png" alt="Settings" width="200" /> |

## Architecture

Shared Razor UI runs in two hosts: **.NET MAUI** (WebView) and a **Blazor Server** web host for browser development.

```text
┌─────────────────────┐     ┌─────────────────────┐
│  MauiMudBlazor      │     │  MauiMudBlazor.Web  │
│  (MAUI / WebView)   │     │  (Blazor Server)    │
└──────────┬──────────┘     └──────────┬──────────┘
           │                           │
           └─────────────┬─────────────┘
                         ▼
              ┌─────────────────────┐
              │  MauiMudBlazor.UI   │  layout, routes, DI
              │  Features.*         │  Calendar, Notes, Todos, Map, …
              └──────────┬──────────┘
                         ▼
              ┌─────────────────────┐
              │  MauiMudBlazor.Data │  EF Core + SQLite
              └─────────────────────┘
```

## Tech stack

- **.NET 10** / **.NET MAUI** Blazor Hybrid (shared Razor UI in a WebView)
- **MudBlazor** component library
- **EF Core** + **SQLite** for local storage
- Companion **ASP.NET Core Blazor Server** host for browser development (`MauiMudBlazor.Web`)

## Project structure

| Path | Role |
|------|------|
| `MauiMudBlazor/` | MAUI host (Windows, Android, …) |
| `MauiMudBlazor.UI/` | Shared Razor UI, layout, routing |
| `MauiMudBlazor.Web/` | Blazor web host (dev / browser) |
| `MauiMudBlazor.Data/` | EF Core, SQLite, repositories |
| `MauiMudBlazor.Features.*` | Feature modules (Calendar, Todos, Notes, Map, …) |
| `MauiMudBlazor.PlaywrightTests/` | E2E tests |
| `docs/` | Developer documentation |

## Network and privacy

| Data | Where it goes |
|------|----------------|
| Notes, events, todos, habits, settings, map places you create | **Only** local SQLite on the device / web host machine — not sent to an app cloud |
| Weather (Dashboard / Sun & Moon), if location is set | [Open-Meteo](https://open-meteo.com/) forecast API (coordinates → temperature / weather codes) |
| Map base map tiles | [CARTO](https://carto.com/) CDN via Leaflet (`basemaps.cartocdn.com`) |
| Driving route geometry (Map trips) | Public [OSRM](https://project-osrm.org/) demo server (`router.project-osrm.org`) |
| Leaflet JS/CSS | Loaded from [unpkg](https://unpkg.com/) CDN |

There is still **no remote account** and **no sync of your personal records**. The web host stores its SQLite under `MauiMudBlazor.Web/App_Data` on that machine and is meant for **trusted/dev** use only.

## Map status

The Map screen is a **work-in-progress preview**, not a finished product feature.

| Works today | Not finished / limited |
|-------------|-------------------------|
| Leaflet map, pan/zoom, place list and filters | Polish UX polish and empty-state guidance |
| Add / edit / delete places and notes | Store / production packaging of map data |
| Trips draft and OSRM route preview | Reliable offline-first map (tiles need network) |
| Import / export on native hosts with file access | Import/export on the web host (unsupported) |
| Unit tests for import/routing helpers | Broad E2E coverage (smoke load only) |

Private sample packages stay outside the repo (`map-import/`, gitignored).

## Language

UI language is **Polish by default**. In **Settings → Language** you can switch to **English**. Strings live in `AppLabels` (`MauiMudBlazor.Shared`).

## Developer mode

In **Settings**, turn on **developer mode**. When enabled:

- Short **screen names** appear in the app bar
- **`DevWatermark`** overlays show Razor **component names** on pages, dialogs, and shared controls (e.g. `CalendarPage`, `NoteCard`, `NavMenu`)

Useful when navigating the UI while exploring or debugging the component tree.

## Tests

- **Unit tests** (xUnit): Calendar and Map feature projects — run in [CI](.github/workflows/ci.yml)
- **E2E** (Playwright): ~67 scenarios across calendar, todos, notes, tags, and more — MAUI/WebView2 or web host
- **Mobile screenshots**: `MainPagesMobileScreenshotTests` (430×844); export with `.\scripts\testing\Export-MobileScreenshots.ps1` (starts an isolated web host)

Details: [docs/testing/PLAYWRIGHT_TESTS.md](docs/testing/PLAYWRIGHT_TESTS.md)

## Run

### Web host (default for development)

```powershell
.\scripts\run-blazor-web.ps1
```

Open [http://localhost:5262](http://localhost:5262). The web host keeps SQLite under `MauiMudBlazor.Web/App_Data` on that machine (still local, not cloud); it is meant for trusted/dev use.

### Android

Build a sideloadable APK:

```powershell
.\scripts\build-android.ps1
```

Install and device steps: [docs/ANDROID.md](docs/ANDROID.md)

### Windows MAUI (optional)

Native Windows build when you need platform-specific behavior (e.g. local notifications). See [docs/DEVELOPMENT.md](docs/DEVELOPMENT.md).

## Documentation

Index: [docs/README.md](docs/README.md)

License: [MIT](LICENSE)
