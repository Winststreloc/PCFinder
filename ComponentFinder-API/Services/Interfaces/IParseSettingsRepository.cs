using ComponentFinder_API.Dtos;
using ComponentFinder_API.Entities;

namespace ComponentFinder_API.Services;

public interface IParseSettingsRepository
{
    Task<List<Domain>> GetDomainsWithTagsAsync();
    Task<bool> AddParseSettingsAsync(ParseSettingsDto dto);
}