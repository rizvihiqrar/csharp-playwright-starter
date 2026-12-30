[![csharp-playwright-starter: page objects, categories, traces on failure, parallel runs, one CI file](docs/banner.svg)](TECHNICAL.md)

# csharp-playwright-starter

A small starter template for browser tests in C#: Playwright for .NET with NUnit, a page object layer, test categories you can pick from the command line, a trace and screenshot kept only when a test fails, parallel runs, and a GitHub Actions file that runs on Chromium and Firefox. It tests a built-in mock help-centre site that ships in the repo, so it needs no outside website and nothing else to start. It is a starting point for a new C# suite, not a framework.

**[Technical guide →](TECHNICAL.md)**

## Installation

```bash
git clone <this repo> && cd csharp-playwright-starter
dotnet build
pwsh tests/Starter.Tests/bin/Debug/net10.0/playwright.ps1 install chromium firefox
```

## Quick start

```bash
dotnet test --settings .runsettings                      # all 10 tests, Chromium by default
dotnet test --settings .runsettings --filter "Category=Smoke"
dotnet test --settings .runsettings -- Playwright.BrowserName=firefox
```

## At a glance

- 10 tests across 3 categories: 3 Smoke, 5 Regression, 2 Accessibility.
- Select a category with `dotnet test --filter "Category=..."`.
- Page objects for the two mock pages; locators use roles and labels, not CSS paths.
- A trace and a full-page screenshot are saved only for failed tests (`test-results/`).
- Tests run in parallel, capped by `NumberOfTestWorkers` in `.runsettings`.
- Retries are off on purpose: a test that needs a second try is reported as failing.
- The mock site is served from a free local port by the test run itself.
- Accessibility checks use axe-core on both pages.
- One CI file: build, install browsers, test on Chromium and Firefox, upload traces on failure.
- Set `BASE_URL` to point the same tests at another copy of the site.

## Results

| Check | Result |
|---|---|
| Tests | 10 passing (3 Smoke, 5 Regression, 2 Accessibility) |
| Repeat runs | 5 full runs on Chromium and 5 on Firefox (10 tests each), no failures, no flake |
| Deliberate breaks | 4 breaks (3 on Chromium, 1 on Firefox), each failed the right test and passed again once put back (see [TECHNICAL.md](TECHNICAL.md#deliberate-breaks)) |

*These numbers come from local runs on one Windows machine. The CI file is written but has not run on GitHub yet.*

## License

MIT
