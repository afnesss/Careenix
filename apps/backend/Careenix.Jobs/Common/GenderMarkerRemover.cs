using System.Text.RegularExpressions;

namespace Careenix.Jobs.Common;

internal static class GenderMarkerRemover
{
    private static readonly Regex GenderMarkerPattern = new(@"\s*\(\s*[mwfdxzž]\s*(?:/\s*[mwfdxzž]\s*){1,2}\)",
         RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public static string Remove(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return text ?? string.Empty;
        }
        return GenderMarkerPattern.Replace(text, "").Trim();
    }
}
