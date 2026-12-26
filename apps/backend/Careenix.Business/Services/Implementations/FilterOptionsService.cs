using System.Linq.Expressions;
using Careenix.Business.Models;
using Careenix.Data;
using Careenix.Data.Constants;
using Careenix.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Careenix.Business.Services.Implementations;

public class FilterOptionsService(CareenixDbContext db) : IFilterOptionsService
{
    public async Task<CityOption[]> GetCityOptions(string? lang)
    {
        var rows = await db.Vacancies
            .Where(v => v.IsActive)
            .SelectMany(v => v.City, (v, city) => new
            {
                City = city,
                Country = v.City.Length == 1 && v.CountryCode.Length == 1 ? v.CountryCode[0] : null
            })
            .GroupBy(x => new { x.City, x.Country })
            .Select(g => new { City = g.Key.City, Country = g.Key.Country, Count = g.Count() })
            .ToListAsync();

        var cities = rows
            .GroupBy(r => r.City)
            .Select(g => new
            {
                Name = g.Key,
                VacancyCount = g.Sum(r => r.Count),
                Country = g.Where(r => r.Country != null)//country kde city je nejvic
                        .OrderByDescending(r => r.Count)
                        .Select(r => r.Country)
                        .FirstOrDefault()
            });

        List<CityOption> cityOptions = new List<CityOption>();

        foreach (var city in cities)
        {
            string label = city.Name;
            string[] aliases = [];

            if (CityNames.ByCanonical.TryGetValue(city.Name, out var names))
            {
                label = lang == "cs" ? names.Cs : city.Name;
                aliases = [.. names.Aliases, lang == "cs" ? city.Name : names.Cs];
            }

            cityOptions.Add(new CityOption
            {
                Name = city.Name,
                Label = label,
                Country = city.Country,
                Aliases = aliases,
                VacancyCount = city.VacancyCount,
            });
        }

        return [.. cityOptions.OrderByDescending(c => c.VacancyCount)];
    }

    public async Task<FilterOptions> GetFilterOptions() => new FilterOptions
    {
        CountryCodes = await GetValueCount(v => v.CountryCode),
        IndustryCodes = await GetValueCount(v => v.IndustryGroup),
        Technologies = await GetValueCount(v => v.Technologies),
    };

    private async Task<ValueCount[]> GetValueCount(Expression<Func<Vacancy, IEnumerable<string>>> select) =>
        await db.Vacancies.Where(v => v.IsActive)
            .SelectMany(select)
            .GroupBy(t => t)
            .Select(g => new ValueCount { Code = g.Key, Count = g.Count() })
            .OrderByDescending(g => g.Count)
            .ToArrayAsync();

}

