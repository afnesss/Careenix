using System.Text.Json.Nodes;
using Careenix.Data.Entities;

namespace Careenix.Jobs.Enrichment.FieldModules;

public class EducationFieldModule : IEnrichmentFieldModule
{
    public string Name => "education";
    public string PromptFragment => "The minimum education level required for this position (not the field of study).";
    public JsonNode SchemaFragment => JsonNode.Parse("""
    {
        "type":["string","null"],
        "enum":["none", "basic", "secondary","secondary-with-exam", "higher-vocational", "bachelor", "master", "doctorate", null]
    }
    """)!;
    public bool isApplicable(Vacancy vacancy) => vacancy.Education is null && !string.IsNullOrWhiteSpace(vacancy.DescriptionText);
    public void Apply(Vacancy vacancy, JsonObject response) => vacancy.Education = response["education"]?.GetValue<string>();
    public string? GetContext(Vacancy vacancy) => null;
}
