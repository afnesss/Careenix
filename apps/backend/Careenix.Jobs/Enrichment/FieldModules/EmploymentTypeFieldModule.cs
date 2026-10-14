using System.Text.Json.Nodes;
using Careenix.Data.Entities;

namespace Careenix.Jobs.Enrichment.FieldModules;

public class EmploymentTypeFieldModule : IEnrichmentFieldModule
{
    public string Name => "employment_type";
    public string PromptFragment => """
      Determine the employment type(s) for this position — full-time, part-time, contract, internship, freelance,
      temporary, or volunteer. Base this on statements in the title or description — the exact word (e.g. "full-time")
      doesn't have to be present; infer it from other clues too, such as a stated weekly hour count (e.g. "20 hours
      per week" implies part-time). If more than one type genuinely applies, return all that apply.

      A standard permanent full-time position is the norm and is usually left unstated, so if nothing in the text
      points to a reduced, temporary, or agreement-based arrangement, return "full-time".
      """;
    public JsonNode SchemaFragment => JsonNode.Parse("""
    {
        "type": "array",
        "items": { "type": "string", "enum": ["full-time", "part-time", "contract", "internship", "freelance", "temporary", "volunteer"] }
    }
    """)!;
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
