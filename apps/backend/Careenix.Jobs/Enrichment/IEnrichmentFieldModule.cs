using System.Text.Json.Nodes;
using Careenix.Data.Entities;

namespace Careenix.Jobs.Enrichment;

public interface IEnrichmentFieldModule
{
    string Name { get; }
    bool isApplicable(Vacancy vacancy);
    string? GetContext(Vacancy vacancy);
    string PromptFragment { get; }
    JsonNode SchemaFragment { get; }
    void Apply(Vacancy vacancy, JsonObject response);
}