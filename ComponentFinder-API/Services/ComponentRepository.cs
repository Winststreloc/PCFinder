using ComponentFinder_API.DB;
using ComponentFinder_API.Dtos;
using ComponentFinder_API.Entities;
using Microsoft.EntityFrameworkCore;

namespace ComponentFinder_API.Services;

public class ComponentRepository(ComponentFinderDBContext context) : IComponentRepository
{
    public Task<List<Component>> GetComponents()
    {
        return context.Components.AsNoTracking().ToListAsync();
    }

    public Task<Component?> GetComponentById(Guid id)
    {
        return context.Components.AsNoTracking().SingleOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Guid?> AddComponent(ComponentDto componentDto)
    {
        var component = new Component
        {
            Id = Guid.NewGuid(),
            Name = componentDto.Name,
            Type = componentDto.Type,
            Url = componentDto.Url,
            CurrentPrice = componentDto.CurrentPrice,
            LowestPrice = componentDto.CurrentPrice,
            LastUpdated = DateTime.Now.ToUniversalTime(),
        };

        var priceHistory = new PriceHistory
        {
            Id = Guid.NewGuid(),
            ComponentId = component.Id,
            Price = componentDto.CurrentPrice,
            Date = DateTime.Now.ToUniversalTime(),
            Url = componentDto.Url,
        };
        
        context.Components.Add(component);
        context.PriceHistories.Add(priceHistory);

        try
        {
            await context.SaveChangesAsync();
            return component.Id;
        }
        catch
        {
            return null;
        }
    }

    public async Task<bool> Update(ComponentDto componentDto)
    {
        var component = await context.Components.SingleOrDefaultAsync(x => x.Id == componentDto.Id);

        if (component == null)
        {
            return false;
        }
        
        component.Name = componentDto.Name;
        component.Url = componentDto.Url;
        component.CurrentPrice = componentDto.CurrentPrice;

        await context.SaveChangesAsync();
        
        return true;
    }

    public async Task<bool> Delete(Guid id)
    {
        var component = await context.Components.SingleOrDefaultAsync(c => c.Id == id);

        if (component == null)
        {
            return false;
        }
        context.Components.Remove(component);
        
        await context.SaveChangesAsync();
        
        return true;
    }
}