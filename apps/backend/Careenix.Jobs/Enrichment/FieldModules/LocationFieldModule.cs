using System.Text.Json.Nodes;
using Careenix.Data.Entities;

namespace Careenix.Jobs.Enrichment.FieldModules;

public class LocationFieldModule : IEnrichmentFieldModule
{
    public string Name => "location";
    public bool isApplicable(Vacancy vacancy) =>
    (!string.IsNullOrWhiteSpace(vacancy.LocationRaw) || !string.IsNullOrWhiteSpace(vacancy.DescriptionText))
      && (vacancy.City.Length == 0 || vacancy.CountryCode.Length == 0);

    public void Apply(Vacancy vacancy, JsonObject response)
    {
        if (response["location"] is not JsonObject location) return;

        var cities = location["city"]?.AsArray().Select(n => n?.GetValue<string>()).Where(c => c is not null) ?? [];
        vacancy.City = [.. vacancy.City, .. cities.Where(c => !vacancy.City.Contains(c!, StringComparer.OrdinalIgnoreCase))!];

        var countries = location["country_code"]?.AsArray().Select(n => n?.GetValue<string>()).Where(c => c is not null) ?? [];
        vacancy.CountryCode = [.. vacancy.CountryCode, .. countries.Where(c => !vacancy.CountryCode.Contains(c!, StringComparer.OrdinalIgnoreCase))!];
    }
    public string? GetContext(Vacancy vacancy)
    {
        var parts = new List<string>();

        if (!string.IsNullOrWhiteSpace(vacancy.LocationRaw))
        {
            parts.Add($"Raw location text: {vacancy.LocationRaw}");
        }
        if (vacancy.City.Length > 0 || vacancy.CountryCode.Length > 0)
        {
            parts.Add($"Already known — city: [{string.Join(", ", vacancy.City)}], country_code: [{string.Join(", ", vacancy.CountryCode)}]. Only report additional ones not already listed.");
        }

        return parts.Count > 0 ? string.Join('\n', parts) : null;
    }
}
