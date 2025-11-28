using System.Globalization;
using System.Text.RegularExpressions;
using PCFinder.Interfaces;
using PuppeteerSharp;

namespace PCFinder.Services;

public partial class ScraperService : IScraperService
{
    private readonly IDomainResolver _domainResolver;
    private readonly ISelectorProvider _selectorProvider;
    private readonly IHtmlLoader _htmlLoader;
    private readonly IPriceExtractor _priceExtractor;
    private readonly IPriceParser _priceParser;

    public ScraperService(
        IDomainResolver domainResolver,
        ISelectorProvider selectorProvider,
        IHtmlLoader htmlLoader,
        IPriceExtractor priceExtractor,
        IPriceParser priceParser)
    {
        _domainResolver = domainResolver;
        _selectorProvider = selectorProvider;
        _htmlLoader = htmlLoader;
        _priceExtractor = priceExtractor;
        _priceParser = priceParser;
    }
    
    public async Task<decimal?> GetPriceAsync(string url)
    {
        if (!await _htmlLoader.ValidateUrlAsync(url))
        {
            return null;
        }
        
        var domain = _domainResolver.ExtractDomain(url);
        var selectors = _selectorProvider.GetSelectors(domain);
        if (selectors == null)
        {
            return null;
        }

        var page = await _htmlLoader.LoadPageAsync(url);
        var raw = await _priceExtractor.ExtractRawPriceAsync(page, selectors);
        return _priceParser.Parse(raw ?? "");
    }
}