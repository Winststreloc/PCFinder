using PuppeteerSharp;

namespace PCFinder.Interfaces;

public interface IBrowserService
{
    Task InitializeAsync();
    Task<IPage> NewPageAsync();
}