using PCFinder.Interfaces;
using PuppeteerSharp;

namespace PCFinder.Services;

public class PriceExtractor : IPriceExtractor
{
    public async Task<string?> ExtractRawPriceAsync(IPage page, List<string> selectors)
    {
        foreach (var selector in selectors)
        {
            try
            {
                var element = await page.WaitForSelectorAsync(selector, new WaitForSelectorOptions { Timeout = 8000 });
                if (element != null)
                {
                    return await page.EvaluateFunctionAsync<string>("el => el.textContent", element);
                }
            }
            catch { }
        }

        return null;
    }
}