using PCFinder.Interfaces.Parsing;
using PCFinder.Models;
using PuppeteerSharp;

namespace PCFinder.Services.Parsing;

public class PriceExtractor : IPriceExtractor
{
    public async Task<string?> ExtractRawPriceAsync(IPage page, ParseSetting parseSetting)
    {
        foreach (var tag in parseSetting.Tags)
        {
            try
            {
                var element = await page.WaitForSelectorAsync(tag, new WaitForSelectorOptions { Timeout = 8000 });
                if (element != null)
                {
                    return await page.EvaluateFunctionAsync<string>("el => el.textContent", element);
                }
            }
            catch
            {
                //ignore
            }
        }

        return null;
    }
}