using System.Text.Json.Nodes;
using Careenix.Data.Entities;

namespace Careenix.Jobs.Enrichment.FieldModules;

public class SalaryFieldModule : IEnrichmentFieldModule
{
    public string Name => "salary";
    public string PromptFragment => """
      Extract the minimum and maximum salary amounts, the currency (as a 3-letter ISO 4217 code, e.g. "CZK", "EUR"), and
      the pay period unit. Normalize the currency and unit regardless of the language they are written in (e.g. Czech
      "měsíčně" or Slovak "mesačne" both mean "month"). If only a single salary figure is given, treat it as the minimum
      and leave the maximum as null. The returned salary amounts must be whole integers — if the text expresses the
      amount in words or with a decimal (e.g. "one and a half thousand", "1.5k"), convert it to the equivalent whole
      number (e.g. 1500). If no salary information is present, return null for all four fields. If a field is listed
      as already known in the context above, you do not need to determine it — any value you return for it is ignored.
      """;
    public JsonNode SchemaFragment => JsonNode.Parse("""
    {
        "type": "object",
        "properties": {
            "salary_min": { "type": ["integer", "null"] },
            "salary_max": { "type": ["integer", "null"] },
            "currency": { "type": ["string", "null"], "enum": ["EUR", "USD", "GBP", "PLN", "CZK", "CHF", null] },
            "unit": { "type": ["string", "null"], "enum": ["year", "month", "week", "day", "hour", "fortnight", null] }
        },
        "required": ["salary_min", "salary_max", "currency", "unit"],
        "additionalProperties": false
    }
    """)!;
    public bool isApplicable(Vacancy vacancy) =>
        vacancy.SalaryMin is null || vacancy.Currency is null || vacancy.SalaryUnit is null;
    public void Apply(Vacancy vacancy, JsonObject response)
    {
        if (response["salary"] is not JsonObject salary)
        {
            return;
        }

        vacancy.SalaryMin ??= salary["salary_min"]?.GetValue<int?>();
        vacancy.SalaryMax ??= salary["salary_max"]?.GetValue<int?>();
        vacancy.Currency ??= salary["currency"]?.GetValue<string>();
        vacancy.SalaryUnit ??= salary["unit"]?.GetValue<string>();
    }
    public string? GetContext(Vacancy vacancy)
    {
        var known = new List<string>();
        if (vacancy.SalaryMin is { } min) known.Add($"salary_min: {min}");
        if (vacancy.SalaryMax is { } max) known.Add($"salary_max: {max}");
        if (vacancy.Currency is { } currency) known.Add($"currency: {currency}");
        if (vacancy.SalaryUnit is { } unit) known.Add($"unit: {unit}");

        return known.Count > 0 ? $"Already known salary fields — {string.Join(", ", known)}." : null;
    }
}
