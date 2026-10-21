using System.Text.Json.Nodes;
using Careenix.Data.Entities;

namespace Careenix.Jobs.Enrichment.FieldModules;

public class LanguageFieldModule : IEnrichmentFieldModule
{
    public string Name => "language";
    public bool isApplicable(Vacancy vacancy) =>
        vacancy.Language.Length == 0 && !string.IsNullOrWhiteSpace(vacancy.DescriptionText);
    public void Apply(Vacancy vacancy, JsonObject response)
    {
        if (response["language"] is not JsonArray languages) return;

        vacancy.Language = [.. languages.OfType<JsonObject>().Select(l =>
        {
            var language = l["language"]!.GetValue<string>().ToLowerInvariant();
            var level = l["level"]?.GetValue<string>();
            return level is null ? language : $"{language}-{level}";
        })];
    }
    public string? GetContext(Vacancy vacancy) => null;
}
