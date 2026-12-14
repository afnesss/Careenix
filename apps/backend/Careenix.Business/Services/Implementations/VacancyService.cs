using Careenix.Business.Matching;
using Careenix.Business.Models;
using Careenix.Data;
using Careenix.Data.Common;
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
    private const decimal RelevanceShare = 0.75m;
    private const decimal FitShare = 0.25m;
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
                query = query.Where(v =>
                    v.CountryCode.Length == 0 ||
                    v.CountryCode.Any(c => preferences.CountryCode.Contains(c)) ||
                    (acceptsRemote && v.RemoteType.Contains("remote")));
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

        string[] matchingSeniority = SeniorityLevels.Matching(preferences.Seniority);

        string[] acceptedEmployment = EmploymentTypes.Expand(preferences.EmploymentType);

        string[] satisfiedEducation = EducationLevels.Satisfied(preferences.Education);

        var (satisfiedLanguage, nearLanguage) = LanguageLevels.Satisfied(preferences.Language);

        if (matchingSeniority.Length > 0)
        {
            query = query.Where(v =>
                v.Seniority.Length == 0 ||
                v.Seniority.Any(s => matchingSeniority.Contains(s)));
        }

        if (acceptedEmployment.Length > 0)
        {
            query = query.Where(v =>
                v.EmploymentType.Length == 0 ||
                v.EmploymentType.Any(e => acceptedEmployment.Contains(e)));
        }

        if (satisfiedLanguage.Length > 0)
        {
            query = query.Where(v => v.Language.All(l => satisfiedLanguage.Contains(l) || nearLanguage.Contains(l)));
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

        MatchWeights weights = matchWeights.For(preferences, matchingSeniority, satisfiedEducation, satisfiedLanguage); //kdyz aspon jedno tak muzeme dat max bodu

        int technologiesCap = MatchWeights.TechnologiesCap(preferences.Technologies);
        decimal technologiesWeight = MatchWeights.PerItem(weights.Technologies, technologiesCap);

        decimal salaryMinNormalized = preferences.SalaryMin is null
            ? 0m
            : NormalizeSalary(preferences.SalaryMin.Value, preferences.Currency ?? "EUR");

        decimal maxScore = weights.Total;
        decimal relevanceMax = weights.DesiredRole + weights.Industry + weights.Technologies;
        decimal fitMax = maxScore - relevanceMax;
        decimal relevanceBase = relevanceMax > 0 ? 0m : 1m; //kdyz nemame zadano nic z relevance tak to nema ovlivnovat result
        decimal relevanceDivisor = relevanceMax > 0 ? relevanceMax : 1m;
        decimal fitBase = fitMax > 0 ? 0m : 1m;
        decimal fitDivisor = fitMax > 0 ? fitMax : 1m;

        var scored = await query
            .Select(v => new
            {
                Vacancy = v,
                SourceName = v.Source.Name,
                SourceLogoUrl = v.Source.LogoUrl,
                Fit =
                    (v.CountryCode.Any(c => preferences.CountryCode.Contains(c)) ? weights.Country : 0m) +
                    (acceptsRemote && v.RemoteType.Contains("remote") || v.City.Any(c => normalizedCities.Contains(EF.Functions.Unaccent(c.ToLower()))) ? weights.City : 0m) +
                    (v.Seniority.Any(s => matchingSeniority.Contains(s)) ? weights.Seniority : 0m) +
                    (v.EmploymentType.Any(e => acceptedEmployment.Contains(e)) ? weights.EmploymentType : 0m) +
                    (v.RemoteType.Any(r => preferences.RemoteType.Contains(r)) ? weights.RemoteType : 0m) +
                    (v.Education == null || satisfiedEducation.Contains(v.Education) ? weights.Education : 0m) +
                    (v.Language.Length == 0
                        ? (v.OriginalLanguage == "" || satisfiedLanguage.Contains(v.OriginalLanguage) ? weights.Language : 0m)
                        : v.Language.All(l => satisfiedLanguage.Contains(l)) ? weights.Language
                        : v.Language.Any(l => satisfiedLanguage.Contains(l) || nearLanguage.Contains(l)) ? weights.Language * 0.5m : 0m) +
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
                        : 0m),
                IsForeign =
                    preferences.CountryCode.Length > 0 &&
                    v.CountryCode.Length > 0 &&
                    !v.CountryCode.Any(c => preferences.CountryCode.Contains(c)),
                Relevance =
                    (v.IndustryGroup.Any(i => preferences.IndustryGroup.Contains(i)) ? weights.Industry : 0m) +
                    (Math.Min(v.Technologies.Count(t => preferences.Technologies.Contains(t)), technologiesCap) * technologiesWeight) +
                    (preferences.DesiredRoles.Any(r => EF.Functions.ILike(v.Title, "%" + r + "%"))
                        ? weights.DesiredRole
                        : minRoleMatches > 0 && roleQueries.Count(q => v.SearchVector.Matches(EF.Functions.WebSearchToTsQuery("cs_unaccent", q))) >= minRoleMatches ? weights.DesiredRole * 0.6m : 0m)
            })
            .Select(x => new
            {
                x.Vacancy,
                x.SourceName,
                x.SourceLogoUrl,
                Score = Math.Round(
                    (RelevanceShare * (relevanceBase + Math.Round(x.Relevance / relevanceDivisor, 4)) +
                     FitShare * (fitBase + Math.Round(x.Fit / fitDivisor, 4))) *
                    (x.IsForeign ? 0.5m : 1m), 4)
            })
            .OrderByDescending(x => x.Score)
            .ThenByDescending(x => x.Vacancy.PostedAt)
            .Take(resultLimit)
            .ToArrayAsync();

        return [.. scored.Select(x => ToMatchedVacancy(
            x.Vacancy,
            x.SourceName,
            x.SourceLogoUrl,
            BuildMatch(x.Vacancy, x.Score, maxScore, preferences, acceptedEmployment, satisfiedEducation, satisfiedLanguage)))];
    }

    public async Task<MatchedVacancy[]> GetLatestVacancies()
    {
        var latest = await db.Vacancies
            .Where(v => v.IsActive)
            .OrderByDescending(v => v.PostedAt ?? v.CreatedAt)
            .Select(v => new { Vacancy = v, SourceName = v.Source.Name, SourceLogoUrl = v.Source.LogoUrl })
            .Take(resultLimit)
            .ToArrayAsync();

        return [.. latest.Select(x => ToMatchedVacancy(x.Vacancy, x.SourceName, x.SourceLogoUrl, null))];
    }

    public async Task<MatchedVacancy?> GetVacancy(Guid id)
    {
        var found = await db.Vacancies
            .Where(v => v.Id == id)
            .Select(v => new { Vacancy = v, SourceName = v.Source.Name, SourceLogoUrl = v.Source.LogoUrl })
            .FirstOrDefaultAsync();

        return found is null ? null : ToMatchedVacancy(found.Vacancy, found.SourceName, found.SourceLogoUrl, null);
    }

    private static MatchedVacancy ToMatchedVacancy(Vacancy vacancy, string sourceName, string? sourceLogoUrl, MatchInfo? match) =>
        new(
            vacancy.Id,
            vacancy.Title,
            new CompanyInfo(vacancy.Company, vacancy.CompanyLogoUrl),
            new SourceInfo(sourceName, sourceLogoUrl, string.IsNullOrWhiteSpace(vacancy.ExternalUrl) ? null : vacancy.ExternalUrl),
            new LocationInfo(vacancy.City, vacancy.CountryCode, vacancy.RemoteType),
            vacancy.SalaryMin is null && vacancy.SalaryMax is null
                ? null
                : new SalaryInfo(vacancy.SalaryMin, vacancy.SalaryMax, vacancy.Currency, vacancy.SalaryUnit),
            vacancy.EmploymentType,
            vacancy.Seniority,
            vacancy.Technologies,
            vacancy.Language,
            vacancy.Education,
            vacancy.PostedAt,
            match);

    private static MatchInfo? BuildMatch(Vacancy vacancy, decimal score, decimal maxScore, Preferences preferences, string[] acceptedEmployment, string[] satisfiedEducation, string[] satisfiedLanguage)
    {
        if (maxScore == 0m) return null;

        int percent = Math.Clamp((int)Math.Round(score * 100m, MidpointRounding.AwayFromZero), 0, 100);

        MatchedCriterion[] criteria =
        [
            // .. Matched(vacancy.CountryCode, preferences.CountryCode, "country"),  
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
            .. Matched(vacancy.City, preferences.City, "city"),
            .. Matched(vacancy.IndustryGroup, preferences.IndustryGroup, "industry"),
        ];

        return new MatchInfo(percent, criteria);
    }

    private static MatchedCriterion[] Matched(string[] values, string[] preferred, string type) =>
        [.. values.Where(preferred.Contains).Select(value => new MatchedCriterion(type, value))];

    private decimal NormalizeSalary(decimal value, string currency) =>
        currency == "CZK" ? value * 0.089m : currency == "USD" ? value * usdToEurCoeficient : value;
}
