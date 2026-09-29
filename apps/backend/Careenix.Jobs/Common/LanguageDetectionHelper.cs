using LanguageDetection;

namespace Careenix.Jobs.Common;

public static class LanguageDetectionHelper
{
    public static string DetectOrEmpty(this LanguageDetector detector, string? text) =>
        string.IsNullOrWhiteSpace(text) ? string.Empty : detector.Detect(text) ?? string.Empty;
}
