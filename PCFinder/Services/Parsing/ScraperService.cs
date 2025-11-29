using PCFinder.Interfaces;
using PCFinder.Interfaces.Parsing;

namespace PCFinder.Services.Parsing;

public class ScraperService : IScraperService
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
        var parseSetting =  await _selectorProvider.GetSelectorsByDomain(domain);
        if (parseSetting == null)
        {
            return null;
        }

        var page = await _htmlLoader.LoadPageAsync(url);
        var raw = await _priceExtractor.ExtractRawPriceAsync(page, parseSetting);
        return _priceParser.Parse(raw ?? "");
    }
}