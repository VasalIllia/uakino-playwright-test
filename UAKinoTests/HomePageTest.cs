using UAKino.UiTests.UAKinoTests.POM;

namespace UAKino.UiTests.UAKinoTests;
using Microsoft.Playwright.NUnit;
using Microsoft.Playwright;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
public class HomePageTest : PageTest
{
    /*[SetUp]
    public async Task Setup()
    {
        await Context.Tracing.StartAsync(new()
        {
            Title = $"{TestContext.CurrentContext.Test.ClassName}.{TestContext.CurrentContext.Test.Name}",
            Screenshots = true,
            Snapshots = true,
            Sources = true
        });
    }

    [TearDown]
    public async Task TearDown()
    {
        await Context.Tracing.StopAsync(new()
        {
            Path = Path.Combine(
                "../../../PagesTested/",
                "playwright-traces",
                $"{TestContext.CurrentContext.Test.ClassName}.{TestContext.CurrentContext.Test.Name}.zip"
            )
        });
    }*/
    public override BrowserNewContextOptions ContextOptions()
    {
        var options = new BrowserNewContextOptions();
        var proxyServer = Environment.GetEnvironmentVariable("PROXY_SERVER");
        
        if (!string.IsNullOrEmpty(proxyServer))
        {
            options.Proxy = new Proxy
            {
                Server = proxyServer,
                Username = Environment.GetEnvironmentVariable("PROXY_USERNAME"),
                Password = Environment.GetEnvironmentVariable("PROXY_PASSWORD")
            };
        }

        return options;
    }
    [Test]
    public async Task HomePageShowsNavigationContentAndFooter()
    {
        var home = new HomePage(Page);
        await home.GotoAsync();

        await Expect(home.Header.FilmsLink).ToBeVisibleAsync();
        await Expect(home.LatestArrivalTitles.First).ToBeVisibleAsync();
        await Expect(home.RightsHoldersLink).ToBeVisibleAsync();
    }

    [Test]
    public async Task CurrentSeriesCarouelShowsNextTitle()
    {
        var home = new HomePage(Page);
        await home.GotoAsync();

        var carousel = home.CurrentSeries;
        var expectedTitle = await carousel.NextTitle.InnerTextAsync();

        await carousel.NextAsync();

        await Expect(carousel.ActiveTitle).ToBeVisibleAsync();
        await Expect(carousel.ActiveTitle).ToHaveTextAsync(expectedTitle);
    }

    [Test]
    public async Task HomePageSearch()
    {
        const string query = "Матриця";
        var home = new HomePage(Page);
        await home.GotoAsync();

        await home.Header.SearchAsync(query);

        var results = new SearchResultsPage(Page);
        var matchingTitle = results.Titles.Filter(new() { HasText = query }).First;
        await Expect(results.Heading).ToBeVisibleAsync();
        await Expect(results.Heading).ToHaveTextAsync("Пошук по сайту");
        await Expect(matchingTitle).ToBeVisibleAsync();
    }
    [Test]
    public async Task TrillerIsVisible()
    {
        await Page.GotoAsync("https://uakino.best/ua/");
        await Page.GetByRole(AriaRole.Link, new() { Name = "ФІЛЬМИ", Exact = true }).HoverAsync();
        await Page.GetByRole(AriaRole.Link, new() { Name = "Трилери" }).First.ClickAsync();
        
        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = "Всі фільми" })).ToBeVisibleAsync();
        await Expect(Page.GetByRole(AriaRole.Heading)).ToContainTextAsync("Дивитися Трилери онлайн українською мовою в HD якості");
    }
}
