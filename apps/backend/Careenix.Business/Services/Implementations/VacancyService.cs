using Careenix.Business.Matching;
using Careenix.Business.Models;
using Careenix.Data;
using Careenix.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Careenix.Business.Services.Implementations;

public class VacancyService(CareenixDbContext dbContext, IUserPreferencesService preferencesService) : IVacancyService
{
    private const decimal czkToEurCoeficient = 0.089m;
    private const decimal usdToEurCoeficient = 0.89m;
    private const int resultLimit = 20;

    public async Task<MatchedVacancy[]> GetBestVacanciesAsync(string? userId)
    {
        Preferences preferences = await preferencesService.GetAsync(userId);

        bool remoteOnly = MatchWeights.IsRemoteOnly(preferences.RemoteType);
        MatchWeights matchWeights = remoteOnly ? MatchWeights.RemoteOnly : MatchWeights.OtherRemoteType;

        IQueryable<Vacancy> query = dbContext.Vacancies
            .Where(v => v.IsActive && !preferences.ExcludedSources.Contains(v.SourceKey));

        if (!remoteOnly)
        {
            query = query.Where(v => v.CountryCode.Length == 0 || v.CountryCode.Any(c => preferences.CountryCode.Contains(c)));
        }
        else
        {
            query = query.Where(v => v.RemoteType.Length == 0 || v.RemoteType.Contains("remote"));
        }

        bool hasRelevancePreferences =
            preferences.DesiredRoles.Length > 0 ||
            preferences.IndustryGroup.Length > 0 ||
            preferences.Technologies.Length > 0; //if user has set something from this fields

        string roleQuery = string.Join(" or ", preferences.DesiredRoles.Select(r => $"\"{r}\""));

        if (hasRelevancePreferences)
        {
            query = query.Where(v =>
                (roleQuery != "" && v.SearchVector.Matches(EF.Functions.WebSearchToTsQuery("cs_unaccent", roleQuery))) ||
                preferences.DesiredRoles.Any(r => EF.Functions.ILike(v.Title, "%" + r + "%")) ||
                v.IndustryGroup.Any(i => preferences.IndustryGroup.Contains(i)) ||
                v.Technologies.Any(t => preferences.Technologies.Contains(t)));
        }

        decimal countryWeight = MatchWeights.PerItem(matchWeights.Country, preferences.CountryCode);
        decimal cityWeight = MatchWeights.PerItem(matchWeights.City, preferences.City);
        decimal industryWeight = MatchWeights.PerItem(matchWeights.Industry, preferences.IndustryGroup);
        decimal seniorityWeight = MatchWeights.PerItem(matchWeights.Seniority, preferences.Seniority);
        decimal employmentWeight = MatchWeights.PerItem(matchWeights.EmploymentType, preferences.EmploymentType);
        decimal remoteWeight = MatchWeights.PerItem(matchWeights.RemoteType, preferences.RemoteType);
        decimal technologiesWeight = MatchWeights.PerItem(matchWeights.Technologies, preferences.Technologies);

        decimal desiredRoleWeight = preferences.DesiredRoles.Length == 0 ? 0m : matchWeights.DesiredRole;
        decimal salaryWeight = preferences.SalaryMin is null ? 0m : matchWeights.Salary;
        decimal salaryMinNormalized = preferences.SalaryMin is null
            ? 0m
            : NormalizeSalary(preferences.SalaryMin.Value, preferences.Currency ?? "EUR");

        decimal maxScore = HasAnyPreference(preferences) ? matchWeights.Total : 0m;

        var scored = await query
            .Select(v => new
            {
                Vacancy = v,
                SourceName = v.Source.Name,
                SourceLogoUrl = v.Source.LogoUrl,
                Score =
                    (v.CountryCode.Count(c => preferences.CountryCode.Contains(c)) * countryWeight) +
                    (v.City.Count(c => preferences.City.Contains(c)) * cityWeight) +
                    (v.IndustryGroup.Count(i => preferences.IndustryGroup.Contains(i)) * industryWeight) +
                    (v.Seniority.Count(s => preferences.Seniority.Contains(s)) * seniorityWeight) +
                    (v.EmploymentType.Count(e => preferences.EmploymentType.Contains(e)) * employmentWeight) +
                    (v.RemoteType.Count(r => preferences.RemoteType.Contains(r)) * remoteWeight) +
                    (v.Technologies.Count(t => preferences.Technologies.Contains(t)) * technologiesWeight) +
                    (preferences.DesiredRoles.Any(r => EF.Functions.ILike(v.Title, "%" + r + "%"))
                        ? desiredRoleWeight
                        : v.SearchVector.Matches(EF.Functions.WebSearchToTsQuery("cs_unaccent", roleQuery)) ? desiredRoleWeight * 0.6m : 0m) +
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
                        ? salaryWeight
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
            x.Vacancy.PostedAt,
            BuildMatch(x.Vacancy, x.Score, maxScore, preferences)))];
    }

    private static bool HasAnyPreference(Preferences preferences) =>
        preferences.DesiredRoles.Length > 0 ||
        preferences.CountryCode.Length > 0 ||
        preferences.City.Length > 0 ||
        preferences.Seniority.Length > 0 ||
        preferences.EmploymentType.Length > 0 ||
        preferences.RemoteType.Length > 0 ||
        preferences.Technologies.Length > 0 ||
        preferences.IndustryGroup.Length > 0 ||
        preferences.SalaryMin is not null;

    private static MatchInfo? BuildMatch(Vacancy vacancy, decimal score, decimal maxScore, Preferences preferences)
    {
        if (maxScore == 0m) return null;

        int percent = Math.Clamp((int)Math.Round(score / maxScore * 100m, MidpointRounding.AwayFromZero), 0, 100);

        MatchedCriterion[] criteria =
        [
            // .. Matched(vacancy.CountryCode, preferences.CountryCode, "country"),  
            .. Matched(vacancy.City, preferences.City, "city"),
            .. Matched(vacancy.IndustryGroup, preferences.IndustryGroup, "industry"),
            .. Matched(vacancy.Seniority, preferences.Seniority, "seniority"),
            .. Matched(vacancy.EmploymentType, preferences.EmploymentType, "employment-type"),
            .. Matched(vacancy.RemoteType, preferences.RemoteType, "remote-type"),
            .. Matched(vacancy.Technologies, preferences.Technologies, "technology"),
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

}
