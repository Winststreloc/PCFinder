using PCFinder.Interfaces;

namespace PCFinder.Services;

public class DomainResolver : IDomainResolver
{
    private static readonly HashSet<string> TwoLevelTlds = new(StringComparer.OrdinalIgnoreCase)
    {
        "shop.by", "co.by", "gov.by", 
        "co.uk", "ac.uk", "gov.uk",
        "com.br", "net.br"
    };

    public string ExtractDomain(string url)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
            return url;

        var host = uri.Host.ToLowerInvariant();
        var parts = host.Split('.', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length <= 2)
            return host;

        var lastTwo = $"{parts[^2]}.{parts[^1]}";

        return TwoLevelTlds.Contains(lastTwo) && parts.Length >= 3
            ? string.Join('.', parts[^3], parts[^2], parts[^1])
            : lastTwo;
    }
}