using System.Globalization;
using LanguageDetection;

namespace Careenix.Jobs.Common;

public static class LanguageDetectionHelper
{
    private static readonly Dictionary<string, string> TwoLetterCodes = CultureInfo
        .GetCultures(CultureTypes.NeutralCultures)
        .Where(c => c.TwoLetterISOLanguageName.Length == 2)
        .GroupBy(c => c.ThreeLetterISOLanguageName)
        .ToDictionary(g => g.Key, g => g.First().TwoLetterISOLanguageName);

    public static string DetectOrEmpty(this LanguageDetector detector, string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return string.Empty;

        string? detected = detector.Detect(text);

        return detected is null ? string.Empty : TwoLetterCodes.GetValueOrDefault(detected, string.Empty);
    }
}
