using System.Text.RegularExpressions;
using Careenix.Jobs.Enums;

namespace Careenix.Jobs.Common;

internal static class CurrencyParser
{
    private static readonly Regex CurrencyPattern = new(@"€|\$|£|zł|Kč|CHF|EUR|USD|GBP|PLN|CZK", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    public static VacancyCurrency? Parse(string? salary)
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
            "€" or "eur" => VacancyCurrency.EUR,
            "$" or "usd" => VacancyCurrency.USD,
            "£" or "gbp" => VacancyCurrency.GBP,
            "zł" or "pln" => VacancyCurrency.PLN,
            "kč" or "czk" => VacancyCurrency.CZK,
            "chf" => VacancyCurrency.CHF,
            _ => null
        };
    }
}
