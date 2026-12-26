using System.Text.Json.Nodes;
using Careenix.Data.Constants;
using Careenix.Data.Entities;

namespace Careenix.Jobs.Enrichment.FieldModules;

public class IndustryFieldModule : IEnrichmentFieldModule
{
    public string Name => "industry";
    public bool isApplicable(Vacancy vacancy) =>
        (!string.IsNullOrWhiteSpace(vacancy.DescriptionText) || vacancy.Category.Length != 0)
        && vacancy.IndustryGroup.Length == 0;
    public void Apply(Vacancy vacancy, JsonObject response)
    {
        if (response["industry"] is not JsonArray industries) return;

        vacancy.IndustryGroup = [.. industries
            .Select(node => node?.GetValue<string>())
            .Where(name => name is not null)
            .Select(name => IscoCategories.CodeByName.GetValueOrDefault(name!))
            .Where(code => code is not null)
            .Distinct()!];
    }
    public string? GetContext(Vacancy vacancy) => vacancy.Category.Length > 0 ? string.Join(", ", vacancy.Category) : null;
}
