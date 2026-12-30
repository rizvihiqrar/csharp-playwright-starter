using Microsoft.Playwright;
using Starter.Tests.Pages;
using Starter.Tests.Support;
using static Microsoft.Playwright.Assertions;

namespace Starter.Tests.Tests;

public class HelpCentreTests : UiTest
{
    [Test, Category("Smoke")]
    public async Task Home_page_loads_with_three_articles()
    {
        var home = new HelpCentrePage(Page);
        await home.OpenAsync();
        await Expect(home.Heading).ToHaveTextAsync("Help Centre (mock)");
        await Expect(home.Articles).ToHaveCountAsync(3);
    }

    [Test, Category("Smoke")]
    public async Task Nav_link_opens_contact_page()
    {
        var home = new HelpCentrePage(Page);
        await home.OpenAsync();
        await home.GoToContactAsync();
        await Expect(new ContactPage(Page).Heading).ToHaveTextAsync("Contact support (mock)");
    }

    [Test, Category("Regression")]
    public async Task Search_filters_articles_and_updates_count()
    {
        var home = new HelpCentrePage(Page);
        await home.OpenAsync();
        await home.SearchAsync("password");
        await Expect(home.Articles).ToHaveCountAsync(1);
        await Expect(home.Count).ToHaveTextAsync("1 article");
    }

    [Test, Category("Regression")]
    public async Task Search_with_no_match_shows_zero()
    {
        var home = new HelpCentrePage(Page);
        await home.OpenAsync();
        await home.SearchAsync("zzz");
        await Expect(home.Articles).ToHaveCountAsync(0);
        await Expect(home.Count).ToHaveTextAsync("0 articles");
    }
}
