using PuppeteerSharp;

namespace PCFinder.Interfaces;

public interface IHtmlLoader
{
    Task<bool> ValidateUrlAsync(string url);
    Task<IPage> LoadPageAsync(string url);
}