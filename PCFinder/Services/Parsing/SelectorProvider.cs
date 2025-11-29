using PCFinder.Interfaces;
using PCFinder.Interfaces.Parsing;
using PCFinder.Models;

namespace PCFinder.Services.Parsing;

public class SelectorProvider(IParseSettingsApi parseSettingsApi) : ISelectorProvider
{
    private static readonly Dictionary<string, List<string>> DefoltSelectors = new()
    {
        { "8bit.by", [".product-price-col-1", ".product-price-bl-mini-value", ".cart_prevs_price"] },
        { "fk.by", [".price-title"] },
        { "force.shop.by", [".current-price"] },
    };

    public Task<ParseSetting[]> GetSelectors()
    {
        return parseSettingsApi.GetAllAsync();
    }

    public Task<ParseSetting> GetSelectorsByDomain(string domain)
    {
        return  parseSettingsApi.GetByDomain(domain);
    }
}