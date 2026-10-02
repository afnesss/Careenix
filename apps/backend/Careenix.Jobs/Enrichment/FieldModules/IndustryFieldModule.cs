using System.Text.Json;
using System.Text.Json.Nodes;
using Careenix.Data.Constants;
using Careenix.Data.Entities;

namespace Careenix.Jobs.Enrichment.FieldModules;

public class IndustryFieldModule : IEnrichmentFieldModule
{
    public string Name => "industry";
    public string PromptFragment => """
      Determine the industry or industries this position belongs to (e.g. "software development", "healthcare",
      "finance", "retail", "manufacturing"). Base this on the title, description, and company context. Return
      concise, lowercase labels. If more than one genuinely applies, return all that apply. If there isn't enough
      information to determine this, return an empty list.
      """;
    public JsonNode SchemaFragment => JsonNode.Parse($$"""
    {
        "type": "array",
        "items": {
            "type": "string",
            "enum": {{JsonSerializer.Serialize(IscoCategories.Names)}}
        }
    }
    """)!;
    public bool isApplicable(Vacancy vacancy) => !string.IsNullOrWhiteSpace(vacancy.DescriptionText) || vacancy.Category.Length != 0;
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
