using System.Text.Json.Nodes;
using Careenix.Data.Entities;
using Careenix.Data.ValueObjects;

namespace Careenix.Jobs.Enrichment.FieldModules;

public class LanguageFieldModule : IEnrichmentFieldModule
{
    public string Name => "language";
    public string PromptFragment => """
      Determine the language(s) required for this position. For each, report the language as its ISO 639-1
      two-letter code (e.g. "en", "cs", "de"), and its required proficiency level using the CEFR scale (a1-c2), or
      "native" if a native/mother-tongue speaker is required. Only use "c2" or "native" when the text explicitly
      states it — do not infer them from general praise like "fluent", "excellent", or "advanced". 
      For such vague descriptions without an exact level, choose the closest
      of b2 or c1 based on how demanding the context is (e.g. daily client-facing communication leans c1, general
      working proficiency leans b2). If the level truly cannot be determined even approximately, leave it null for
      that language.
      """;
    public JsonNode SchemaFragment => JsonNode.Parse("""
    {
        "type": "array",
        "items": {
            "type": "object",
            "properties": {
                "language": { "type": "string", "pattern": "^[a-z]{2}$" },
                "level": { "type": ["string", "null"], "enum": ["a1", "a2", "b1", "b2", "c1", "c2", "native"] }
            },
            "required": ["language", "level"],
            "additionalProperties": false
        }
    }
    """)!;
    public bool isApplicable(Vacancy vacancy) =>
        vacancy.Language.Count == 0 && !string.IsNullOrWhiteSpace(vacancy.DescriptionText);
    public void Apply(Vacancy vacancy, JsonObject response)
    {
        if (response["language"] is not JsonArray languages) return;

        vacancy.Language = [.. languages.OfType<JsonObject>().Select(l => new LanguageRequirement
        {
            Language = l["language"]!.GetValue<string>(),
            Level = l["level"]?.GetValue<string>()
        })];
    }
    public string? GetContext(Vacancy vacancy) => null;
}
