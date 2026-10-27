using Careenix.Business.Matching;
using Careenix.Business.Models;
using Careenix.Data;
using Careenix.Data.Common;
using Careenix.Data.Constants;
using Careenix.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Pgvector;
using Pgvector.EntityFrameworkCore;

namespace Careenix.Business.Services.Implementations;

public class VacancyService(CareenixDbContext db, IUserPreferencesService preferencesService) : IVacancyService
{
    private const decimal czkToEurCoeficient = 0.089m;
    private const decimal usdToEurCoeficient = 0.89m;
    private const int resultLimit = 20;
    private const double minSimilarity = 0.45;

    public async Task<MatchedVacancy[]> GetBestVacancies(string? userId)
    {
        Preferences preferences = await preferencesService.GetAsync(userId);
        Vector? userEmbedding = await db.UserPreferences.Where(p => p.UserId == userId).Select(p => p.Embedding).FirstOrDefaultAsync();

        bool remoteOnly = MatchWeights.IsRemoteOnly(preferences.RemoteType);
        bool acceptsRemote = preferences.RemoteType.Length == 0 || preferences.RemoteType.Contains("remote");
        MatchWeights matchWeights = remoteOnly ? MatchWeights.RemoteOnly : MatchWeights.OtherRemoteType;

        IQueryable<Vacancy> query = db.Vacancies
            .Where(v => v.IsActive && !preferences.ExcludedSources.Contains(v.SourceKey));
        string[] normalizedCities = [.. preferences.City.Select(TextNormalizer.Normalize)];
        if (!remoteOnly)
        {
            if (preferences.CountryCode.Length > 0)
            {
                query = query.Where(v => v.CountryCode.Length == 0 || v.CountryCode.Any(c => preferences.CountryCode.Contains(c)));
            }

            if (!acceptsRemote && preferences.City.Length > 0)
            {
                query = query.Where(v =>
                    v.City.Any(c => normalizedCities.Contains(EF.Functions.Unaccent(c.ToLower())) ||
                    (v.City.Length == 0 && !v.RemoteType.Contains("remote"))));
            }
        }
        else
        {
            query = query.Where(v => v.RemoteType.Length == 0 || v.RemoteType.Contains("remote"));
        }

        bool hasRelevancePreferences =
            preferences.DesiredRoles.Length > 0 ||
            preferences.IndustryGroup.Length > 0 ||
            preferences.Technologies.Length > 0; //if user has set something from this fields

        string[] roleQueries = [.. preferences.DesiredRoles.Select(r => $"\"{r}\"")];
        int minRoleMatches = Math.Min(2, roleQueries.Length);

        var (exactSeniority, nearSeniority) = SeniorityLevels.Expand(preferences.Seniority);
        string[] allowedSeniority = [.. exactSeniority, .. nearSeniority];

        string[] acceptedEmployment = EmploymentTypes.Expand(preferences.EmploymentType);

        string[] satisfiedEducation = EducationLevels.Satisfied(preferences.Education);

        var (satisfiedLanguage, nearLanguage) = LanguageLevels.Satisfied(preferences.Language);

        if (exactSeniority.Length > 0)
        {
            query = query.Where(v =>
                v.Seniority.Length == 0 ||
                v.Seniority.Any(s => exactSeniority.Contains(s)) ||
                v.Seniority.All(s => allowedSeniority.Contains(s)));
        }

        if (userEmbedding is not null)
        {
            query = query.Where(v => v.Embedding == null || v.Embedding.CosineDistance(userEmbedding) <= 1 - minSimilarity);
        }

        if (hasRelevancePreferences)
        {
            query = query.Where(v =>
                (minRoleMatches > 0 && roleQueries.Count(q => v.SearchVector.Matches(EF.Functions.WebSearchToTsQuery("cs_unaccent", q))) >= minRoleMatches) ||
                preferences.DesiredRoles.Any(r => EF.Functions.ILike(v.Title, "%" + r + "%")) ||
                v.IndustryGroup.Any(i => preferences.IndustryGroup.Contains(i)) ||
                v.Technologies.Any(t => preferences.Technologies.Contains(t)));
        }

        MatchWeights weights = matchWeights.For(preferences, exactSeniority, satisfiedEducation, satisfiedLanguage); //kdyz aspon jedno tak muzeme dat max bodu

        decimal technologiesWeight = MatchWeights.PerItem(weights.Technologies, preferences.Technologies); //kdyz je jeden match a ostatni ne tak je to horsi nez 2 matche

        decimal salaryMinNormalized = preferences.SalaryMin is null
            ? 0m
            : NormalizeSalary(preferences.SalaryMin.Value, preferences.Currency ?? "EUR");

        decimal maxScore = weights.Total;

        var scored = await query
            .Select(v => new
            {
                Vacancy = v,
                SourceName = v.Source.Name,
                SourceLogoUrl = v.Source.LogoUrl,
                Score =
                    (v.CountryCode.Any(c => preferences.CountryCode.Contains(c)) ? weights.Country : 0m) +
                    (acceptsRemote && v.RemoteType.Contains("remote") || v.City.Any(c => normalizedCities.Contains(EF.Functions.Unaccent(c.ToLower()))) ? weights.City : 0m) +
                    (v.IndustryGroup.Any(i => preferences.IndustryGroup.Contains(i)) ? weights.Industry : 0m) +
                    (v.Seniority.Any(s => exactSeniority.Contains(s)) ? weights.Seniority
                        : v.Seniority.Any(s => nearSeniority.Contains(s)) ? weights.Seniority * 0.5m : 0m) +
                    (v.EmploymentType.Any(e => acceptedEmployment.Contains(e)) ? weights.EmploymentType : 0m) +
                    (v.RemoteType.Any(r => preferences.RemoteType.Contains(r)) ? weights.RemoteType : 0m) +
                    (v.Education == null || satisfiedEducation.Contains(v.Education) ? weights.Education : 0m) +
                    (v.Language.Length == 0
                        ? (v.OriginalLanguage == "" || satisfiedLanguage.Contains(v.OriginalLanguage) ? weights.Language : 0m)
                        : v.Language.All(l => satisfiedLanguage.Contains(l)) ? weights.Language
                        : v.Language.Any(l => satisfiedLanguage.Contains(l) || nearLanguage.Contains(l)) ? weights.Language * 0.5m : 0m) +
                    (v.Technologies.Count(t => preferences.Technologies.Contains(t)) * technologiesWeight) +
                    (preferences.DesiredRoles.Any(r => EF.Functions.ILike(v.Title, "%" + r + "%"))
                        ? weights.DesiredRole
                        : minRoleMatches > 0 && roleQueries.Count(q => v.SearchVector.Matches(EF.Functions.WebSearchToTsQuery("cs_unaccent", q))) >= minRoleMatches ? weights.DesiredRole * 0.6m : 0m) +
                    (v.SalaryMin != null &&
                        (v.Currency == "CZK" ? v.SalaryMin.Value * czkToEurCoeficient
                            : v.Currency == "USD" ? v.SalaryMin.Value * usdToEurCoeficient
                            : v.SalaryMin.Value) *
                        (v.SalaryUnit == "hour" ? 160m //other units to month
                            : v.SalaryUnit == "day" ? 21m
                            : v.SalaryUnit == "week" ? 4.33m
                            : v.SalaryUnit == "fortnight" ? 2.17m
                            : v.SalaryUnit == "year" ? 1m / 12m
                            : 1m) >= salaryMinNormalized
                        ? weights.Salary
                        : 0m)
            })
            .OrderByDescending(x => x.Score)
            .ThenByDescending(x => x.Vacancy.PostedAt)
            .Take(resultLimit)
            .ToArrayAsync();

        return [.. scored.Select(x => new MatchedVacancy(
            x.Vacancy.Id,
            x.Vacancy.Title,
            new CompanyInfo(x.Vacancy.Company, x.Vacancy.CompanyLogoUrl),
            new SourceInfo(x.SourceName, x.SourceLogoUrl),
            new LocationInfo(x.Vacancy.City, x.Vacancy.CountryCode, x.Vacancy.RemoteType),
            x.Vacancy.SalaryMin is null && x.Vacancy.SalaryMax is null
                ? null
                : new SalaryInfo(x.Vacancy.SalaryMin, x.Vacancy.SalaryMax, x.Vacancy.Currency, x.Vacancy.SalaryUnit),
            x.Vacancy.EmploymentType,
            x.Vacancy.Seniority,
            x.Vacancy.Technologies,
            x.Vacancy.Language,
            x.Vacancy.Education,
            x.Vacancy.PostedAt,
            BuildMatch(x.Vacancy, x.Score, maxScore, preferences, acceptedEmployment, satisfiedEducation, satisfiedLanguage)))];
    }

    private static MatchInfo? BuildMatch(Vacancy vacancy, decimal score, decimal maxScore, Preferences preferences, string[] acceptedEmployment, string[] satisfiedEducation, string[] satisfiedLanguage)
    {
        if (maxScore == 0m) return null;

        int percent = Math.Clamp((int)Math.Round(score / maxScore * 100m, MidpointRounding.AwayFromZero), 0, 100);

        MatchedCriterion[] criteria =
        [
            // .. Matched(vacancy.CountryCode, preferences.CountryCode, "country"),  
            .. Matched(vacancy.City, preferences.City, "city"),
            .. Matched(vacancy.IndustryGroup, preferences.IndustryGroup, "industry"),
            .. Matched(vacancy.Seniority, preferences.Seniority, "seniority"),
            .. Matched(vacancy.EmploymentType, acceptedEmployment, "employment-type"),
            .. Matched(vacancy.RemoteType, preferences.RemoteType, "remote-type"),
            .. Matched(vacancy.Technologies, preferences.Technologies, "technology"),
            .. Matched(vacancy.Language, satisfiedLanguage, "language"),
            .. (vacancy.Education is { } education && satisfiedEducation.Contains(education)
                ? [new MatchedCriterion("education", education)]
                : Array.Empty<MatchedCriterion>()),
            .. preferences.DesiredRoles
                .Where(role => vacancy.Title.Contains(role, StringComparison.OrdinalIgnoreCase))
                .Select(role => new MatchedCriterion("desired-role", role)),
        ];

        return new MatchInfo(percent, criteria);
    }

    private static MatchedCriterion[] Matched(string[] values, string[] preferred, string type) =>
        [.. values.Where(preferred.Contains).Select(value => new MatchedCriterion(type, value))];

    private decimal NormalizeSalary(decimal value, string currency) =>
        currency == "CZK" ? value * 0.089m : currency == "USD" ? value * usdToEurCoeficient : value;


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
}
