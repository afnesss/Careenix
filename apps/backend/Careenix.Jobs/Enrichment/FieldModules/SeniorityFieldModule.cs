using System.Text.Json.Nodes;
using Careenix.Data.Entities;

namespace Careenix.Jobs.Enrichment.FieldModules;

public class SeniorityFieldModule : IEnrichmentFieldModule
{
    public string Name => "seniority";
    public string PromptFragment => """
    Determine the seniority level(s) for this position. 
    Base this on explicit keywords in the title or description, on the years of experience required, 
    or on the overall context of responsibilities and requirements when no explicit level is stated. 
    If it isn't clear which single level applies, return multiple adjacent levels rather than guessing one. 
    If there isn't enough information to even approximate a level, return an empty list."
    """;
    public JsonNode SchemaFragment => JsonNode.Parse("""
    {
        "type": "array",
        "items": {
            "type": "string",
            "enum": ["no-experience", "trainee", "junior", "middle", "senior", "staff", "principal", "lead", "head"]
        }
    }
    """)!;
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
