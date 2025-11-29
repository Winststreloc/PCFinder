using PCFinder.Models;
using PuppeteerSharp;

namespace PCFinder.Interfaces.Parsing;

public interface IPriceExtractor
{
    Task<string?> ExtractRawPriceAsync(IPage page, ParseSetting parseSetting);
}