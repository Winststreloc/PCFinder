using ComponentFinder_API.Dtos;
using ComponentFinder_API.Entities;

namespace ComponentFinder_API.Services;

public interface IComponentRepository
{
    Task<List<Component>> GetComponents();
    Task<Component?> GetComponentById(Guid id);
    Task<Guid?> AddComponent(ComponentDto componentDto);
    Task<bool> Update(ComponentDto component);
    Task<bool> Delete(Guid id);
}