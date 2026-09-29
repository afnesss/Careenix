using System.Text.Json.Nodes;
using Careenix.Data.Entities;

namespace Careenix.Jobs.Enrichment.FieldModules;

public class EmploymentTypeFieldModule : IEnrichmentFieldModule
{
    public string Name => "employment_type";
    public string PromptFragment => """
      Determine the employment type(s) for this position — full-time, part-time, contract, internship, freelance,
      temporary, or volunteer. Base this on explicit statements in the title or description. If more than one type
      genuinely applies, return all that apply. If there isn't enough information to determine this, return an
      empty list.
      """;
    public JsonNode SchemaFragment => JsonNode.Parse("""
    {
        "type": "array", "items": { "type": "string" },
        "enum": ["full-time", "part-time", "contract", "internship", "freelance", "temporary", "volunteer"]
    }
    """)!;
    public bool isApplicable(Vacancy vacancy) =>
        vacancy.EmploymentType.Length == 0 && !string.IsNullOrWhiteSpace(vacancy.DescriptionText);
    public void Apply(Vacancy vacancy, JsonObject response) => vacancy.EmploymentType = response["employment_type"]?.GetValue<string[]>() ?? [];
    public string? GetContext(Vacancy vacancy) => null;
}
