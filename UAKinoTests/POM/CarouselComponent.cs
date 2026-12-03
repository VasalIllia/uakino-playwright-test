using Microsoft.Playwright;

namespace UAKino.UiTests.UAKinoTests.POM;

public sealed class CarouselComponent
{
    private readonly ILocator _nextButton;

    public CarouselComponent(ILocator section)
    {
        ActiveTitle = section.Locator(".swiper-slide-active a.movie-title");
        NextTitle = section.Locator(".swiper-slide-next a.movie-title");
        _nextButton = section.GetByRole(AriaRole.Button, new() { Name = "Next slide", Exact = true });
    }

    public ILocator ActiveTitle { get; }
    public ILocator NextTitle { get; }

    public async Task NextAsync()
    {
        await _nextButton.ClickAsync();
    } 
}
