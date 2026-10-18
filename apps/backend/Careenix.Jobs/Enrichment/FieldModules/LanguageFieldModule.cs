using System.Text.Json.Nodes;
using Careenix.Data.Entities;
using Careenix.Data.ValueObjects;

namespace Careenix.Jobs.Enrichment.FieldModules;

public class LanguageFieldModule : IEnrichmentFieldModule
{
    public string Name => "language";
    public string PromptFragment => """
        Determine the language(s) required for this position. For each, report the ISO 639-1 code (e.g. "en", "cs",
        "de") and the required CEFR level (a1-c2), or "native" for a native/mother-tongue requirement.

        Report a level only when the posting gives real evidence for it. If you are not confident which level is
        meant, return null. Null is the correct answer here, not a failure. Never guess a level from the absence
        of information, and never infer it from the language the posting itself is written in.

        When the text does give evidence:
        - basic, passive, reading docs only -> a2
        - intermediate, conversational -> b1
        - communicative, good, working knowledge, fluent, excellent, everyday team/client communication -> b2
        - c1 only if explicitly "advanced/C1" AND the role centres on the language (writing, translation,
            negotiations, sales, support in that language)
        - c2/native only if explicitly stated

        A language listed with no qualifier gets level null. Still report the language itself — null means
        "required, level unknown", not "not required".
      """;
    public JsonNode SchemaFragment => JsonNode.Parse("""
    {
        "type": "array",
        "items": {
            "type": "object",
            "properties": {
                "language": { "type": "string"},
                "level": { "type": ["string", "null"], "enum": ["a1", "a2", "b1", "b2", "c1", "c2", "native", null] }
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
