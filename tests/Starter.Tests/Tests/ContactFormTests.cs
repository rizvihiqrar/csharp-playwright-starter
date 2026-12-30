using Starter.Tests.Pages;
using Starter.Tests.Support;
using static Microsoft.Playwright.Assertions;

namespace Starter.Tests.Tests;

public class ContactFormTests : UiTest
{
    [Test, Category("Smoke")]
    public async Task Valid_request_is_accepted()
    {
        var form = new ContactPage(Page);
        await form.OpenAsync();
        await form.SubmitAsync("sam@example.com", "Billing", "Where is my invoice?");
        await Expect(form.Status).ToHaveTextAsync("Request sent. Reference MOCK-1001.");
    }

    [Test, Category("Regression")]
    public async Task Bad_email_is_rejected()
    {
        var form = new ContactPage(Page);
        await form.OpenAsync();
        await form.SubmitAsync("not-an-email", "Account", "Hello");
        await Expect(form.Status).ToHaveTextAsync("Enter a valid email address.");
    }

    [Test, Category("Regression")]
    public async Task Missing_topic_is_rejected()
    {
        var form = new ContactPage(Page);
        await form.OpenAsync();
        await form.SubmitAsync("sam@example.com", null, "Hello");
        await Expect(form.Status).ToHaveTextAsync("Choose a topic.");
    }

    [Test, Category("Regression")]
    public async Task Empty_message_is_rejected()
    {
        var form = new ContactPage(Page);
        await form.OpenAsync();
        await form.SubmitAsync("sam@example.com", "Account", "   ");
        await Expect(form.Status).ToHaveTextAsync("Write a message.");
    }
}
