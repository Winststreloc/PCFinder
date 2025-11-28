using PCFinder.Interfaces.Http;

namespace PCFinder.Services;

public class TokenProvider : ITokenProvider
{
    private string? _token;

    public void SetToken(string token) => _token = token;
    public Task<string?> GetTokenAsync() => Task.FromResult(_token);
}