using System.Globalization;
using System.Text;

namespace Careenix.Data.Common;

public static class TextNormalizer
{
    public static string Normalize(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        var chars = value.ToLowerInvariant()
            .Normalize(NormalizationForm.FormD)
            .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark);

        return string.Join(' ', new string(chars.ToArray())
            .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
    }
}
