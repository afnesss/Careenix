namespace Careenix.Jobs.Common;

internal static class ForeignScriptDetector
{
    private const double MaxForeignShare = 0.1;

    public static bool IsForeign(string? text)
    {
        if (string.IsNullOrEmpty(text)) return false;

        int letters = 0;
        int foreign = 0;

        foreach (char c in text)
        {
            if (!char.IsLetter(c)) continue;

            letters++;
            if (!IsAllowedScript(c)) foreign++;
        }

        return letters > 0 && (double)foreign / letters > MaxForeignShare;
    }

    private static bool IsAllowedScript(char c) =>
        c <= '\u024F' // latin with diacritics
        || c is >= '\u1E00' and <= '\u1EFF' // additional latin
        || c is >= '\u0370' and <= '\u04FF'; // greek and cyrillic
}
