using Starter.Tests.Support;

namespace Starter.Tests;

// SetUpFixture applies to its own namespace and below, so it lives in Starter.Tests, not Starter.Tests.Support.
/// <summary>Starts the mock site once for the whole run. BASE_URL overrides it (for example to point at a deployed copy).</summary>
[SetUpFixture]
public class Hooks
{
    private static StaticSite? _site;
    public static string BaseUrl { get; private set; } = "";

    [OneTimeSetUp]
    public void Start()
    {
        var stale = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "test-results");
        if (Directory.Exists(stale)) Directory.Delete(stale, true); // never mix old failures into this run
        var env = Environment.GetEnvironmentVariable("BASE_URL");
        if (!string.IsNullOrWhiteSpace(env)) { BaseUrl = env.TrimEnd('/') + "/"; return; }
        _site = new StaticSite(StaticSite.FindSiteFolder());
        BaseUrl = _site.BaseUrl;
    }

    [OneTimeTearDown]
    public void Stop() => _site?.Dispose();
}
