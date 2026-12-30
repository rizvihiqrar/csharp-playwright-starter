using Microsoft.Playwright;

namespace Starter.Tests.Pages;

/// <summary>Page object for the mock contact form.</summary>
public class ContactPage(IPage page)
{
    public ILocator Heading => page.GetByRole(AriaRole.Heading, new() { Level = 1 });
    public ILocator Status => page.GetByRole(AriaRole.Status);

    public async Task OpenAsync() => await page.GotoAsync("contact.html");

    public async Task SubmitAsync(string email, string? topic, string message)
    {
        await page.GetByLabel("Email").FillAsync(email);
        if (topic != null) await page.GetByLabel("Topic").SelectOptionAsync(topic);
        await page.GetByLabel("Message").FillAsync(message);
        await page.GetByRole(AriaRole.Button, new() { Name = "Send request" }).ClickAsync();
    }
}
