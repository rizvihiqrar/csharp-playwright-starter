using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;

namespace Starter.Tests.Support;

/// <summary>
/// Base class: a fresh context per test, a trace recorded for every test and kept only when the test fails.
/// Parallelism is set once here, so every test class runs in parallel with the others.
/// </summary>
[Parallelizable(ParallelScope.Self)]
public abstract class UiTest : PageTest
{
    private static readonly string OutDir = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "test-results");

    public override BrowserNewContextOptions ContextOptions() => new()
    {
        BaseURL = Hooks.BaseUrl,
        ViewportSize = new ViewportSize { Width = 1280, Height = 720 },
        Locale = "en-CA",
    };

    [SetUp]
    public async Task StartTrace() =>
        await Context.Tracing.StartAsync(new() { Screenshots = true, Snapshots = true, Sources = false });

    [TearDown]
    public async Task StopTrace()
    {
        var failed = TestContext.CurrentContext.Result.Outcome.Status == NUnit.Framework.Interfaces.TestStatus.Failed;
        var name = string.Concat(TestContext.CurrentContext.Test.FullName.Select(c => char.IsLetterOrDigit(c) ? c : '_'));
        Directory.CreateDirectory(OutDir);
        if (failed)
        {
            var shot = Path.GetFullPath(Path.Combine(OutDir, $"{name}.png"));
            await Page.ScreenshotAsync(new() { Path = shot, FullPage = true });
            TestContext.AddTestAttachment(shot);
            var zip = Path.GetFullPath(Path.Combine(OutDir, $"{name}.zip"));
            await Context.Tracing.StopAsync(new() { Path = zip });
            TestContext.AddTestAttachment(zip);
        }
        else
        {
            await Context.Tracing.StopAsync();
        }
    }
}
