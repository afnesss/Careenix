using System.Text.Json.Nodes;
using Careenix.Data.Entities;

namespace Careenix.Jobs.Enrichment;

public interface IEnrichmentFieldModule
{
    string Name { get; }
    bool isApplicable(Vacancy vacancy);
    string? GetContext(Vacancy vacancy);
    void Apply(Vacancy vacancy, JsonObject response);
}