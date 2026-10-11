using System.Text.Json.Nodes;
using Careenix.Data.Entities;

namespace Careenix.Jobs.Enrichment.FieldModules;

public class LocationFieldModule : IEnrichmentFieldModule
{
    public string Name => "location";
    public string PromptFragment => """
        Determine the city or cities and the country code(s) where this position is located. Use
        ISO 3166-1 alpha-2 country codes (two-letter, uppercase, e.g. "CZ", "AT", "SK"). If the
        position is available in multiple cities or countries, list all of them.
        Values under "Raw location text" are unparsed source text — extract cities and country
        codes from it, and from the description. Derive the country code from the city when the
        text does not state the country (e.g. "Vienna" → "AT", "Košice" → "SK", "Brno" → "CZ").
        Write city names in English when an established English name exists (e.g. "Praha" →
        "Prague", "Wien" → "Vienna", "Warszawa" → "Warsaw"); otherwise keep the local name.
        Do not repeat any value listed under "Already known" — report only ones missing from it.
        A city already listed there under its local name counts as known — do not add its
        English form.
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
            parts.Add($"Raw location text: {vacancy.LocationRaw}");
        }
        if (vacancy.City.Length > 0 || vacancy.CountryCode.Length > 0)
        {
            parts.Add($"Already known — city: [{string.Join(", ", vacancy.City)}], country_code: [{string.Join(", ", vacancy.CountryCode)}]. Only report additional ones not already listed.");
        }

        return parts.Count > 0 ? string.Join('\n', parts) : null;
    }
}
