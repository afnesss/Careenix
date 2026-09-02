using System.Text.RegularExpressions;

namespace Careenix.Jobs.Common;

internal static class CurrencyParser
{
    private static readonly Regex CurrencyPattern = new(@"€|\$|£|zł|Kč|CHF|EUR|USD|GBP|PLN|CZK", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    public static string? Parse(string? salary)
    {
        if (string.IsNullOrWhiteSpace(salary))
        {
            return null;
        }

        var match = CurrencyPattern.Match(salary);
        if (!match.Success)
        {
            return null;
        }

        return match.Value.ToLowerInvariant() switch
        {
            "€" or "eur" => "EUR",
            "$" or "usd" => "USD",
            "£" or "gbp" => "GBP",
            "zł" or "pln" => "PLN",
            "kč" or "czk" => "CZK",
            "chf" => "CHF",
            _ => null
        };
    }
}
