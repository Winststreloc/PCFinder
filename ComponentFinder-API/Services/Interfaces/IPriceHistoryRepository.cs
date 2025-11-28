using ComponentFinder_API.Dtos;
using ComponentFinder_API.Entities;

namespace ComponentFinder_API.Services;

public interface IPriceHistoryRepository
{
    Task<List<PriceHistory>> GetHistoryByComponentId(Guid componentId);
    Task<bool> AddPriceHistory(PriceHistoryDto priceHistoryDto);
}