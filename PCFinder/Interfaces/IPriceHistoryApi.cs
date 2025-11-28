using PCFinder.Models;

namespace PCFinder.Interfaces;

public interface IPriceHistoryApi
{
    Task<List<PriceHistory>> GetPriceHistoryAsync(Guid componentId);
    Task AddPriceHistoryAsync(PriceHistory priceHistory);
}