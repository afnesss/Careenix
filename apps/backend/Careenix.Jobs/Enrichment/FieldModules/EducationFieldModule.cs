using System.Text.Json.Nodes;
using Careenix.Data.Entities;

namespace Careenix.Jobs.Enrichment.FieldModules;

public class EducationFieldModule : IEnrichmentFieldModule
{
    public string Name => "education";
    public bool isApplicable(Vacancy vacancy) => vacancy.Education is null && !string.IsNullOrWhiteSpace(vacancy.DescriptionText);
    public void Apply(Vacancy vacancy, JsonObject response) => vacancy.Education = response["education"]?.GetValue<string>();
    public string? GetContext(Vacancy vacancy) => null;
}
