using Microsoft.Playwright;

namespace UAKino.UiTests.UAKinoTests.POM;

public sealed class HeaderComponent
{
    private readonly SearchComponent _search;

    public HeaderComponent(ILocator header)
    {
        var navigation = header.GetByRole(AriaRole.Navigation);
        FilmsLink = navigation.GetByRole(AriaRole.Link, new() { Name = "ФІЛЬМИ", Exact = true });
        _search = new SearchComponent(header);
    }

    public ILocator FilmsLink { get; }

    public async Task SearchAsync(string query)
    {
       await _search.SubmitAsync(query);
    } 
}
