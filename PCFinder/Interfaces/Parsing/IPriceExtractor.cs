using PuppeteerSharp;

namespace PCFinder.Interfaces;

public interface IPriceExtractor
{
    Task<string?> ExtractRawPriceAsync(IPage page, List<string> selectors);
}