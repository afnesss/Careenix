using System.Text.Json.Nodes;
using Careenix.Data.Entities;

namespace Careenix.Jobs.Enrichment.FieldModules;

public class TechnologiesFieldModule : IEnrichmentFieldModule
{
    public string Name => "technologies";
    public bool isApplicable(Vacancy vacancy) =>
        vacancy.Technologies.Length == 0 && !string.IsNullOrWhiteSpace(vacancy.DescriptionText);
    public void Apply(Vacancy vacancy, JsonObject response)
    {
        if (response["technologies"] is not JsonArray technologies) return;

        vacancy.Technologies = [.. technologies
            .Select(n => n?.GetValue<string>()?.Trim().ToLowerInvariant())
            .Where(t => !string.IsNullOrEmpty(t))
            .Distinct()!];
    }
    public string? GetContext(Vacancy vacancy) => null;
}
