using System.Text.Json.Nodes;
using Careenix.Data.Entities;

namespace Careenix.Jobs.Enrichment.FieldModules;

public class LocationFieldModule : IEnrichmentFieldModule
{
    public string Name => "location";
    public string PromptFragment => """
      Determine the city or cities and the ISO country code(s) where this position is located, if provided. If the
      position is available in multiple cities or countries, list all of them. If cities/countries are already listed
      as known in the context above, only report additional ones not already listed — do not repeat them.
      """;
    public JsonNode SchemaFragment => JsonNode.Parse("""
    {
        "type": "object",
        "properties": {
            "city": { "type": "array", "items": { "type": "string" } },
            "country_code": { "type": "array", "items": { "type": "string" } }
        },
        "required": ["city", "country_code"],
        "additionalProperties": false
    }
    """)!;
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
            parts.Add(vacancy.LocationRaw);
        }
        if (vacancy.City.Length > 0 || vacancy.CountryCode.Length > 0)
        {
            parts.Add($"Already known — city: [{string.Join(", ", vacancy.City)}], country_code: [{string.Join(", ", vacancy.CountryCode)}]. Only report additional ones not already listed.");
        }

        return parts.Count > 0 ? string.Join('\n', parts) : null;
    }
}
