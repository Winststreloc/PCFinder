using PCFinder.Interfaces;
using PuppeteerSharp;

namespace PCFinder.Services;

public class BrowserService : IBrowserService, IAsyncDisposable
{
    private IBrowser? _browser;

    public async Task InitializeAsync()
    {
        await new BrowserFetcher().DownloadAsync();
        _browser = await Puppeteer.LaunchAsync(new LaunchOptions
        {
            Headless = true,
            Args = ["--no-sandbox", "--disable-notifications"]
        });
    }

    public async Task<IPage> NewPageAsync()
    {
        if (_browser == null)
            throw new InvalidOperationException("Browser not initialized");

        return await _browser.NewPageAsync();
    }

    public async ValueTask DisposeAsync()
    {
        if (_browser != null)
            await _browser.CloseAsync();
    }
}