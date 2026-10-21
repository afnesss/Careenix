using System.Text.Json.Nodes;
using Careenix.Data.Entities;
using Careenix.Data.ValueObjects;

namespace Careenix.Jobs.Enrichment.FieldModules;

public class LanguageFieldModule : IEnrichmentFieldModule
{
    public string Name => "language";
    public bool isApplicable(Vacancy vacancy) =>
        vacancy.Language.Count == 0 && !string.IsNullOrWhiteSpace(vacancy.DescriptionText);
    public void Apply(Vacancy vacancy, JsonObject response)
    {
        if (response["language"] is not JsonArray languages) return;

        vacancy.Language = [.. languages.OfType<JsonObject>().Select(l => new LanguageRequirement
        {
            Language = l["language"]!.GetValue<string>(),
            Level = l["level"]?.GetValue<string>()
        })];
    }
    public string? GetContext(Vacancy vacancy) => null;
}
