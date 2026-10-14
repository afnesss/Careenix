using System.Text.Json.Nodes;
using Careenix.Data.Entities;
using Careenix.Jobs.Enums;
using Careenix.Jobs.Extensions;

namespace Careenix.Jobs.Enrichment.FieldModules;

public class RemoteTypeFieldModule : IEnrichmentFieldModule
{
    public string Name => "remote_type";
    public string PromptFragment => """
      Determine the work arrangement type(s) for this position — on-site, hybrid, or remote. Base this on explicit
      statements in the description (e.g. "fully remote", "hybrid, 2 days in the office", "on-site only", "HO" —
      short for "Home Office", common in CZ/DE/AT postings, meaning remote). If more
      than one arrangement genuinely applies, return all that apply. If there isn't enough information to determine
      this, return an empty list.
      """;
    public JsonNode SchemaFragment => JsonNode.Parse("""
    {
        "type": "array",
        "items": { "type": "string", "enum": ["on-site", "hybrid", "remote"] }
    }
    """)!;
    public bool isApplicable(Vacancy vacancy) =>
        vacancy.RemoteType.Length == 0 && !string.IsNullOrWhiteSpace(vacancy.DescriptionText);
    public void Apply(Vacancy vacancy, JsonObject response)
    {
        if (response["remote_type"] is not JsonArray types) return;

        string[] remoteTypes = [.. types
            .Select(node => node?.GetValue<string>())
            .Where(type => type is not null)!];

        vacancy.RemoteType = remoteTypes.Length > 0
            ? remoteTypes
            : [VacancyRemoteType.OnSite.ToKebabCase()];
    }
    public string? GetContext(Vacancy vacancy) => null;
}
