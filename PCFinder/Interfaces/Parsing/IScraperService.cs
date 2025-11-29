namespace PCFinder.Interfaces.Parsing;

public interface IScraperService
{
    Task<decimal?> GetPriceAsync(string url);
}