using PCFinder.Interfaces;

namespace PCFinder.Services;

public class SelectorProvider : ISelectorProvider
{
    private static readonly Dictionary<string, List<string>> Selectors = new()
    {
        { "8bit.by", [".product-price-col-1", ".product-price-bl-mini-value", ".cart_prevs_price"] },
        { "fk.by", [".price-title"] },
        { "force.shop.by", [".current-price"] },
    };

    public List<string>? GetSelectors(string domain)
    {
        return Selectors.GetValueOrDefault(domain);
    }
}