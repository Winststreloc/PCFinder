using PCFinder.Models;

namespace PCFinder.Interfaces.Parsing;

public interface ISelectorProvider
{
    Task<ParseSetting[]> GetSelectors();
    Task<ParseSetting> GetSelectorsByDomain(string domain);
}