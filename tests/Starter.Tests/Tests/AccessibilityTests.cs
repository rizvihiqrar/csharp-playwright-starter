using Deque.AxeCore.Commons;
using Deque.AxeCore.Playwright;
using Starter.Tests.Support;

namespace Starter.Tests.Tests;

public class AccessibilityTests : UiTest
{
    [TestCase("index.html"), TestCase("contact.html")]
    [Category("Accessibility")]
    public async Task Page_has_no_axe_violations(string path)
    {
        await Page.GotoAsync(path);
        AxeResult result = await Page.RunAxe();
        var summary = string.Join("; ", result.Violations.Select(v => $"{v.Id} ({v.Nodes.Length})"));
        Assert.That(result.Violations, Is.Empty, $"axe violations on {path}: {summary}");
    }
}
