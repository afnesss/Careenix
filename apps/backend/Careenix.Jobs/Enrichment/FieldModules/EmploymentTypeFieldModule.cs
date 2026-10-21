using System.Text.Json.Nodes;
using Careenix.Data.Entities;

namespace Careenix.Jobs.Enrichment.FieldModules;

public class EmploymentTypeFieldModule : IEnrichmentFieldModule
{
    public string Name => "employment_type";
    public bool isApplicable(Vacancy vacancy) =>
        vacancy.EmploymentType.Length == 0 && !string.IsNullOrWhiteSpace(vacancy.DescriptionText);
    public void Apply(Vacancy vacancy, JsonObject response)
    {
        if (response["employment_type"] is not JsonArray types) return;

        vacancy.EmploymentType = [.. types
            .Select(node => node?.GetValue<string>())
            .Where(type => type is not null)!];
    }
    public string? GetContext(Vacancy vacancy) => null;
}
