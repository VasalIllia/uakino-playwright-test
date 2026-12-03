using Microsoft.Playwright;

namespace UAKino.UiTests.UAKinoTests.POM;

public sealed class HomePage
{
    private readonly IPage _page;
    public HeaderComponent Header { get; }
    public CarouselComponent CurrentSeries { get; }
    public ILocator LatestArrivalTitles { get; }
    public ILocator RightsHoldersLink { get; }
    
    public HomePage(IPage page)
    {
        _page = page;
        Header = new HeaderComponent(page.GetByRole(AriaRole.Banner));

        var seriesLabel = page.GetByText("Актуальні серіали", new() { Exact = true });
        var seriesSection = page.Locator(".main-section-inner").Filter(new() { Has = seriesLabel });
        CurrentSeries = new CarouselComponent(seriesSection);

        var arrivalsLabel = page.GetByText("Останні надходження", new() { Exact = true });
        var arrivalsSection = page.Locator(".right-side").Filter(new() { Has = arrivalsLabel });
        LatestArrivalTitles = arrivalsSection.Locator(".movie-item.short-item a.movie-title");

        var footer = page.GetByRole(AriaRole.Contentinfo);
        RightsHoldersLink = footer.GetByRole(AriaRole.Link, new() { Name = "Правовласникам", Exact = true });
    }

    public async Task GotoAsync()
    {
        await _page.GotoAsync("https://uakino.best/ua/");
    }
}
