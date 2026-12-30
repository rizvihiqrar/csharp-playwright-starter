[← Back to overview](README.md)

# Technical guide

Contents: [Layout](#layout) · [Features](#features) · [Configuration](#configuration) · [CI integration](#ci-integration) · [Deliberate breaks](#deliberate-breaks) · [FAQ](#faq) · [Troubleshooting](#troubleshooting) · [Development](#development)

## Layout

```text
site/                          built-in mock help centre (index.html, contact.html)
tests/Starter.Tests/
  Hooks.cs                     starts the mock site once per run (or reads BASE_URL)
  Support/StaticSite.cs        tiny local file server on a free port
  Support/UiTest.cs            base class: context options, trace per test, parallel scope
  Pages/                       page objects (HelpCentrePage, ContactPage)
  Tests/                       HelpCentreTests, ContactFormTests, AccessibilityTests
.runsettings                   workers and headless setting
.github/workflows/ci.yml       Chromium and Firefox matrix
```

## Features

### The mock target

`site/` holds two small static pages: a searchable article list and a contact form with validation. Everything on them is mock and illustrative. `StaticSite` serves the folder on a free local port, so no test touches a third-party site. Set `BASE_URL` to run the same tests against another copy.

### Page objects

Each page is a class that takes an `IPage` and exposes locators and actions. Tests call the actions and assert on the locators, so a changed selector is fixed in one place.

```csharp
var home = new HelpCentrePage(Page);
await home.OpenAsync();
await home.SearchAsync("password");
await Expect(home.Articles).ToHaveCountAsync(1);
```

Locators use `GetByRole` and `GetByLabel`, which also means the pages must stay accessible for the tests to find things.

### Categories

| Category | Tests | Purpose |
|---|---|---|
| Smoke | 3 | Page loads, navigation, one happy-path form submit |
| Regression | 5 | Search filtering, form validation messages |
| Accessibility | 2 | axe-core scan of each page |

```bash
dotnet test --settings .runsettings --filter "Category=Smoke"
dotnet test --settings .runsettings --filter "Category=Smoke|Category=Accessibility"
```

### Traces and screenshots on failure

`UiTest` starts a Playwright trace in `[SetUp]`. In `[TearDown]` it keeps the trace (`.zip`) and a full-page screenshot only if the test failed, in `tests/Starter.Tests/test-results/`, and attaches both to the test result. Passing tests discard theirs. The folder is emptied at the start of each run so old failures never mix in. Open a trace with `pwsh tests/Starter.Tests/bin/Debug/net10.0/playwright.ps1 show-trace <file>.zip`.

### Parallel runs

`UiTest` carries `[Parallelizable(ParallelScope.Self)]`, so test classes and cases run in parallel. `NumberOfTestWorkers` in `.runsettings` caps the count. Each test gets its own browser context, so tests share nothing.

### Retries off, flaky tests fail

There is no `[Retry]` anywhere. A test that fails once fails the run. A flaky test is a bug to fix, not to hide, so the policy is: if a test passes on a re-run, treat that as a defect, find the cause and add a check. CI uses `fail-fast: false` so one browser failing does not hide the other.

## Configuration

| Setting | Where | Default | What it does |
|---|---|---|---|
| `NumberOfTestWorkers` | `.runsettings` | 4 | Tests running at once |
| `DefaultTimeout` | `.runsettings` | 60000 | Per-test timeout in ms |
| `Headless` | `.runsettings` | true | Run without a window |
| `Playwright.BrowserName` | command line after `--` | chromium | `chromium`, `firefox` or `webkit` |
| `BROWSER` | environment | chromium | Same as above |
| `BASE_URL` | environment | local mock site | Point the tests at another copy of the site |

## CI integration

[`.github/workflows/ci.yml`](.github/workflows/ci.yml) runs on push to main and on pull requests. Matrix: `chromium` and `firefox`. Steps: setup .NET 10, build, install the matching browser, run `dotnet test`, upload `test-results/` as an artifact only when the job fails.

```yaml
- run: pwsh tests/Starter.Tests/bin/Release/net10.0/playwright.ps1 install --with-deps ${{ matrix.browser }}
- run: dotnet test --configuration Release --no-build --settings .runsettings -- Playwright.BrowserName=${{ matrix.browser }}
- if: failure()
  uses: actions/upload-artifact@v4
  with: { name: "traces-${{ matrix.browser }}", path: tests/Starter.Tests/test-results/ }
```

The workflow has not run on GitHub yet (this repo has no remote). Its commands were run locally.

## Deliberate breaks

Each break was made on purpose, the suite was run, and the break was put back. All four failed the expected tests and the suite passed again afterwards.

| Break | Browser | Failed |
|---|---|---|
| Change a validation message in `contact.html` | Firefox | `Missing_topic_is_rejected` (trace and screenshot saved) |
| Remove one article from `index.html` | Chromium | `Home_page_loads_with_three_articles` |
| Detach the search label from its input | Chromium | axe test for `index.html`, plus both search tests (label locator not found) |
| Rename `#count` in the page object | Chromium | both search tests that read the count |

## FAQ

### Why NUnit and not xUnit or MSTest?
`Microsoft.Playwright.NUnit` gives a ready `PageTest` base class with context-per-test. The same ideas carry over to the other two.

### Why a local mock site?
Tests stay fast, offline and free of someone else's changes. It also makes deliberate breaks easy to do.

### Can I use it for a real site?
Replace `site/` and the page objects, or set `BASE_URL`. Keep the base class and the CI file.

## Troubleshooting

| Problem | Cause | Fix |
|---|---|---|
| `Executable doesn't exist` | Browsers not installed | Run the `playwright.ps1 install` command from the README |
| `playwright.ps1` not found | Project not built yet | Run `dotnet build` first |
| Tests time out on a busy machine | Too many workers | Lower `NumberOfTestWorkers` |
| Firefox run still uses Chromium | `BrowserName` set in `.runsettings` | Leave it out of the file; pass it after `--` |

## Development

```bash
dotnet build
dotnet test --settings .runsettings
dotnet test --settings .runsettings -- Playwright.BrowserName=firefox
```

Requires the .NET 10 SDK and PowerShell (`pwsh` or Windows PowerShell) for the browser install script.
