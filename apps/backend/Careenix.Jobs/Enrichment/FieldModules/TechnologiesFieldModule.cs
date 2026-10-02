using System.Text.Json.Nodes;
using Careenix.Data.Entities;

namespace Careenix.Jobs.Enrichment.FieldModules;

public class TechnologiesFieldModule : IEnrichmentFieldModule
{
    public string Name => "technologies";
    public string PromptFragment => """
      List the named technologies, tools, software, frameworks, programming languages and platforms this position
      requires (e.g. "react", "postgresql", "kubernetes", "sap", "excel", "autocad", "photoshop"). Include only
      concrete named products — never generic skills, personal qualities or qualifications such as "communication",
      "teamwork", "computer literacy" or "driving licence". Use the common canonical name in lowercase, without
      versions or suffixes: "react" not "React.js" or "React 18", "postgresql" not "Postgres", "c#" not "CSharp".
      List only what the text actually mentions — never infer what a position of this kind usually needs. Return an
      empty list if none are mentioned.
      """;
    public JsonNode SchemaFragment => JsonNode.Parse("""
    {
        "type": "array",
        "items": { "type": "string" }
    }
    """)!;
    public bool isApplicable(Vacancy vacancy) =>
        vacancy.Technologies.Length == 0 && !string.IsNullOrWhiteSpace(vacancy.DescriptionText);
    public void Apply(Vacancy vacancy, JsonObject response)
    {
        if (response["technologies"] is not JsonArray technologies) return;

        vacancy.Technologies = [.. technologies
            .Select(n => n?.GetValue<string>()?.Trim().ToLowerInvariant())
            .Where(t => !string.IsNullOrEmpty(t))
            .Distinct()!];
    }
    public string? GetContext(Vacancy vacancy) => null;
}
