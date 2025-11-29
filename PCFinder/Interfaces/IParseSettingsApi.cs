using PCFinder.Contract.Dtos;
using PCFinder.Models;

namespace PCFinder.Interfaces;

public interface IParseSettingsApi
{
    Task<ParseSetting[]> GetAllAsync();
    Task<bool> AddAsync(ParseSettingDto setting);

    Task<ParseSetting> GetByDomain(string domain);
}