using System.Text.RegularExpressions;

namespace Careenix.Jobs.Common;

internal static class ContactInfoRemover
{
    private static readonly Regex EmailPattern = new(@"[\w.+-]+@[\w-]+\.[a-z]{2,}", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex PhonePattern = new(@"\b(\+420[\s.-]?)?(\d{3}[\s.-]?){2}\d{3}\b", RegexOptions.Compiled);
    public static string Remove(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return text ?? string.Empty;
        }

        var segments = text.Split('.', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var clean = segments.Where(segment => !ContainsContactInfo(segment));

        return string.Join(". ", clean);
    }
    private static bool ContainsContactInfo(string segment) => EmailPattern.IsMatch(segment) || PhonePattern.IsMatch(segment);
}
