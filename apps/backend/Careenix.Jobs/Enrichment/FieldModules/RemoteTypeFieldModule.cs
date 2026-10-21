using System.Text.Json.Nodes;
using Careenix.Data.Entities;
using Careenix.Jobs.Enums;
using Careenix.Jobs.Extensions;

namespace Careenix.Jobs.Enrichment.FieldModules;

public class RemoteTypeFieldModule : IEnrichmentFieldModule
{
    public string Name => "remote_type";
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
