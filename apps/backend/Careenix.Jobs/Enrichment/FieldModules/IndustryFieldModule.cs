using System.Text.Json;
using System.Text.Json.Nodes;
using Careenix.Data.Constants;
using Careenix.Data.Entities;

namespace Careenix.Jobs.Enrichment.FieldModules;

public class IndustryFieldModule : IEnrichmentFieldModule
{
    public string Name => "industry";
    public string PromptFragment => """
      Classify this position into one or more of the occupation groups allowed by the schema, choosing only from
      those exact values. Pick the most specific group that genuinely fits: when a specialised IT group applies
      (e.g. "Frontend Developer", "DevOps / Site Reliability Engineer", "QA / Test Engineer"), prefer it over the
      broad "Software Developers" or "Database & Network Specialists". Return more than one group only when the
      position genuinely spans them — do not list near-synonyms as a hedge. If the text does not allow a confident
      classification, return an empty list rather than guessing.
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
