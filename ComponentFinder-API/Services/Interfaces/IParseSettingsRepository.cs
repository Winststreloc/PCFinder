using ComponentFinder_API.Dtos;
using ComponentFinder_API.Entities;

namespace ComponentFinder_API.Services.Interfaces;

public interface IParseSettingsRepository
{
    Task<Domain?> GetDomain(string domain);
    Task<List<Domain>> GetDomainsWithTagsAsync();
    Task<bool> AddParseSettingsAsync(ParseSettingsDto dto);
}