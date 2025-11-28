namespace PCFinder.Interfaces.Http;

public interface ITokenProvider
{
    Task<string?> GetTokenAsync();
}