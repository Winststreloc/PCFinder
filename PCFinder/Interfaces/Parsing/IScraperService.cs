namespace PCFinder.Interfaces;

public interface IScraperService
{
    Task<decimal?> GetPriceAsync(string url);
}