using Microsoft.Playwright;

namespace UAKino.UiTests.UAKinoTests.POM;

internal sealed class SearchComponent
{
    private readonly ILocator _openSearch;
    private readonly ILocator _searchInput;
    private readonly ILocator _sendButton;

    public SearchComponent(ILocator header)
    {
        _openSearch = header.Locator("#show-search");
        var form = header.Locator("#quicksearch");
        _searchInput = form.GetByPlaceholder("Введіть слово для пошуку...");
        _sendButton = form.GetByRole(AriaRole.Button, new() { Name = "Знайти", Exact = true });
    }

    public async Task SubmitAsync(string query)
    {
        await _openSearch.ClickAsync();
        await _searchInput.FillAsync(query);
        await _sendButton.ClickAsync();
    }
}
