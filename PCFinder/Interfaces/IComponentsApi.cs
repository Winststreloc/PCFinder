using PCFinder.Models;

namespace PCFinder.Interfaces;

public interface IComponentsApi
{
    Task<Component?> GetComponentByIdAsync(Guid id);
    Task<List<Component>?> GetAllComponentsAsync();
    Task UpdateComponentAsync(Component component);
    Task DeleteComponentAsync(Guid componentId);
    Task<Guid> AddComponentAsync(Component newComponent);
}