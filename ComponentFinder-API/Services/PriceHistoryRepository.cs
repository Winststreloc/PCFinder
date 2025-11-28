using ComponentFinder_API.DB;
using ComponentFinder_API.Dtos;
using ComponentFinder_API.Entities;
using Microsoft.EntityFrameworkCore;

namespace ComponentFinder_API.Services;

public class PriceHistoryRepository(ComponentFinderDBContext context) : IPriceHistoryRepository
{
    public async Task<List<PriceHistory>> GetHistoryByComponentId(Guid componentId)
    {
        var priceHistories = await context.PriceHistories
            .AsNoTracking()
            .Where(p => p.ComponentId == componentId)
            .ToListAsync();
        
        return priceHistories;
    }

    public async Task<bool> AddPriceHistory(PriceHistoryDto priceHistoryDto)
    {
        var priceHistory = new PriceHistory
        {
            Id = Guid.NewGuid(),
            ComponentId = priceHistoryDto.ComponentId,
            Price = priceHistoryDto.Price,
            Date = priceHistoryDto.Date.ToUniversalTime(),
            Url = priceHistoryDto.Url,
        };
        
        context.PriceHistories.Add(priceHistory);
        
        await context.SaveChangesAsync();
        
        return true;
    }
}