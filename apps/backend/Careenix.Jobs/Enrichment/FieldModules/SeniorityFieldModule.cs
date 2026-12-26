using System.Text.Json.Nodes;
using Careenix.Data.Entities;

namespace Careenix.Jobs.Enrichment.FieldModules;

public class SeniorityFieldModule : IEnrichmentFieldModule
{
    public string Name => "seniority";
    public bool isApplicable(Vacancy vacancy) => vacancy.Seniority.Length == 0 && !string.IsNullOrWhiteSpace(vacancy.DescriptionText);
    public void Apply(Vacancy vacancy, JsonObject response)
    {
        if (response["seniority"] is not JsonArray levels) return;

        vacancy.Seniority = [.. levels
            .Select(node => node?.GetValue<string>())
            .Where(level => level is not null)!];
    }
    public string? GetContext(Vacancy vacancy) => null;
}
