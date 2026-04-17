# Project documentation

Documentation in this folder is organized by topic.
`CLAUDE.md` stays in the repository root as the AI / tooling guidance file.
Public app overview: [README.md](../README.md).

Local map import packages and instructions (`map-import/`, `docs/map-import/`) are outside the repository — see `.gitignore`.

## Development and running

- [DEVELOPMENT.md](DEVELOPMENT.md) — host startup, database, and general procedures.
- [ANDROID.md](ANDROID.md) — APK build and Android device install.
- [tools/DATA_SEEDER.md](tools/DATA_SEEDER.md) — DataSeeder usage.

## Testing

- [testing/PLAYWRIGHT_TESTS.md](testing/PLAYWRIGHT_TESTS.md) — MAUI/Playwright E2E tests.
- [testing/ANDROID_NOTIFICATION_TESTS.md](testing/ANDROID_NOTIFICATION_TESTS.md) — on-device notification verification scenarios.

## Extra materials

- [TEMPLATES_AND_COMMITS.md](TEMPLATES_AND_COMMITS.md) — template catalog and commit message examples.
- [screenshots/](screenshots/) — mobile UI PNGs for the root README (regenerate with `.\scripts\testing\Export-MobileScreenshots.ps1`).
