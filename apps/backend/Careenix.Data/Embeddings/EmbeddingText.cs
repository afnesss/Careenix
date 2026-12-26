using Careenix.Data.Constants;
using Careenix.Data.Entities;

namespace Careenix.Data.Embeddings;

public static class EmbeddingText
{
    public const int Dimensions = 512;

    public static string ForVacancy(Vacancy vacancy) =>
        Build([vacancy.Title, .. vacancy.Category], vacancy.IndustryGroup, vacancy.Technologies);

    public static string ForPreferences(UserPreferences preferences) =>
        Build(preferences.DesiredRoles, preferences.IndustryGroup, preferences.Technologies);

    private static string Build(string[] roles, string[] industryCodes, string[] technologies)
    {
        string[] industries = [.. industryCodes
            .Select(code => IscoCategories.NameByCode.GetValueOrDefault(code))
            .OfType<string>()];

        List<string> lines = [];

        if (roles.Length > 0)
            lines.Add($"Role: {string.Join(", ", roles)}");

        if (industries.Length > 0)
            lines.Add($"Industry: {string.Join(", ", industries)}");

        if (technologies.Length > 0)
            lines.Add($"Technologies: {string.Join(", ", technologies)}");

        return string.Join("\n", lines);
    }
}
