using PCFinder.Interfaces;
using PuppeteerSharp;

namespace PCFinder.Services;

public class HTMLLoader(IBrowserService browser) : IHtmlLoader
{
    public async Task<bool> ValidateUrlAsync(string url)
    {
        await using var page = await browser.NewPageAsync();
        try
        {
            var response = await page.GoToAsync(url, new NavigationOptions { Timeout = 15000 });

            return response != null && (int)response.Status >= 200 && (int)response.Status < 300;
        }
        catch
        {
            return false;
        }
    }
    
    public async Task<IPage> LoadPageAsync(string url)
    {
        var page = await browser.NewPageAsync();
        
        await page.SetUserAgentAsync(
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 Chrome/120 Safari/537.36");

        await page.GoToAsync(url, new NavigationOptions
        {
            WaitUntil = [WaitUntilNavigation.Networkidle2, WaitUntilNavigation.DOMContentLoaded],
            Timeout = 30000
        });

        return page;
    }
}