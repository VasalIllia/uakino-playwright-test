using Microsoft.Playwright;

namespace UAKino.UiTests.UAKinoTests.POM;

public sealed class SearchResultsPage
{
    public SearchResultsPage(IPage page)
    {
        Heading = page.GetByRole(AriaRole.Heading, new() { Level = 1 });
        Titles = page.Locator("#dle-content .movie-item.short-item a.movie-title");
    }

    public ILocator Heading { get; }
    public ILocator Titles { get; }
}
