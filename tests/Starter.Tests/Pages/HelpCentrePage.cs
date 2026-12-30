using Microsoft.Playwright;

namespace Starter.Tests.Pages;

/// <summary>Page object for the mock article list. Locators are role- and label-based, not CSS paths.</summary>
public class HelpCentrePage(IPage page)
{
    public ILocator Heading => page.GetByRole(AriaRole.Heading, new() { Level = 1 });
    public ILocator SearchBox => page.GetByLabel("Search articles");
    public ILocator Articles => page.Locator("#articles li:not([hidden])");
    public ILocator Count => page.Locator("#count");

    public async Task OpenAsync() => await page.GotoAsync("index.html");
    public async Task SearchAsync(string text) => await SearchBox.FillAsync(text);
    public async Task GoToContactAsync() => await page.GetByRole(AriaRole.Link, new() { Name = "Contact support" }).ClickAsync();
}
