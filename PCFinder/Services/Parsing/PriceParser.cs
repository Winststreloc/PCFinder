using System.Globalization;
using System.Text.RegularExpressions;
using PCFinder.Interfaces;

namespace PCFinder.Services;

public partial class PriceParser : IPriceParser
{
    public decimal? Parse(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            return null;

        var cleaned = raw
            .Replace("\u00A0", "")
            .Replace("\u2009", "")
            .Replace("\u202F", "")
            .Trim();

        cleaned = PriceRegex().Replace(cleaned, "");

        if (string.IsNullOrWhiteSpace(cleaned))
            return null;

        if (cleaned.Contains('.') && cleaned.Contains(','))
            cleaned = cleaned.Replace(".", "").Replace(",", ".");
        else if (cleaned.Contains(','))
            cleaned = cleaned.Replace(',', '.');

        return decimal.TryParse(cleaned, NumberStyles.Any, CultureInfo.InvariantCulture, out var price)
            ? price
            : null;
    }

    [GeneratedRegex(@"[^\d.,]")]
    private static partial Regex PriceRegex();
}