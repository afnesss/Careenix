using System.Text.Json.Nodes;
using Careenix.Data.Entities;

namespace Careenix.Jobs.Enrichment.FieldModules;

public class SalaryFieldModule : IEnrichmentFieldModule
{
    public string Name => "salary";
    public bool isApplicable(Vacancy vacancy) =>
        vacancy.SalaryMin is null || vacancy.Currency is null || vacancy.SalaryUnit is null;
    public void Apply(Vacancy vacancy, JsonObject response)
    {
        if (response["salary"] is not JsonObject salary)
        {
            return;
        }

        vacancy.SalaryMin ??= salary["salary_min"]?.GetValue<decimal?>();
        vacancy.SalaryMax ??= salary["salary_max"]?.GetValue<decimal?>();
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
