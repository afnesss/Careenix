using System.Text.RegularExpressions;

namespace Careenix.Jobs.Common;

internal static class SalaryAmountParser
{
    private static readonly Regex NumberPattern = new(@"\d[\d.,\s]*\d|\d", RegexOptions.Compiled);
    public static readonly string[] KnownUnits = ["year", "month", "week", "day", "hour", "fortnight"];
    public static (int? Min, int? Max) ParseRange(string? salary)
    {
        if (string.IsNullOrWhiteSpace(salary))
        {
            return (null, null);
        }

        var numbers = NumberPattern.Matches(salary)
            .Select(m => new string(m.Value.Where(char.IsDigit).ToArray()))
            .Select(digits => int.TryParse(digits, out var n) ? n : (int?)null)
            .Where(n => n is not null)
            .Select(n => n!.Value)
            .ToArray();

        return numbers.Length switch
        {
            0 => (null, null),
            1 => (numbers[0], null),
            _ => (numbers[0], numbers[1])
        };
    }
}
