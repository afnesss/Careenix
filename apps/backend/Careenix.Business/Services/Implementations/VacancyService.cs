using Careenix.Business.Matching;
using Careenix.Business.Models;
using Careenix.Data;
using Careenix.Data.Common;
using Careenix.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Pgvector;
using Pgvector.EntityFrameworkCore;

namespace Careenix.Business.Services.Implementations;

public class VacancyService(CareenixDbContext db, IUserPreferencesService preferencesService, ICurrentUser currentUser) : IVacancyService
{
    private string UserId => currentUser.UserId;

    private const decimal czkToEurCoeficient = 0.089m;
    private const decimal usdToEurCoeficient = 0.89m;
    private const int pageSize = 20;
    private const decimal RelevanceShare = 0.75m;
    private const decimal FitShare = 0.25m;
    private const double minSimilarity = 0.45;

    public async Task<VacancyPage> GetBestVacancies(int page)
    {
        Preferences preferences = await preferencesService.GetAsync();
        Vector? userEmbedding = await db.UserPreferences.Where(p => p.UserId == UserId).Select(p => p.Embedding).FirstOrDefaultAsync();

        MatchContext ctx = CreateContext(preferences);
        bool remoteOnly = MatchWeights.IsRemoteOnly(preferences.RemoteType);

        IQueryable<Vacancy> query = db.Vacancies
            .Where(v => v.IsActive && !preferences.ExcludedSources.Contains(v.SourceKey));
        if (!remoteOnly)
        {
            if (preferences.CountryCode.Length > 0)
            {
                query = query.Where(v =>
                    v.CountryCode.Length == 0 ||
                    v.CountryCode.Any(c => preferences.CountryCode.Contains(c)) ||
                    (ctx.AcceptsRemote && v.RemoteType.Contains("remote")));
            }

            if (!ctx.AcceptsRemote && preferences.City.Length > 0)
            {
                query = query.Where(v =>
                    v.City.Any(c => ctx.NormalizedCities.Contains(EF.Functions.Unaccent(c.ToLower())) ||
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

        if (ctx.MatchingSeniority.Length > 0)
        {
            query = query.Where(v =>
                v.Seniority.Length == 0 ||
                v.Seniority.Any(s => ctx.MatchingSeniority.Contains(s)));
        }

        if (ctx.AcceptedEmployment.Length > 0)
        {
            query = query.Where(v =>
                v.EmploymentType.Length == 0 ||
                v.EmploymentType.Any(e => ctx.AcceptedEmployment.Contains(e)));
        }

        if (ctx.SatisfiedLanguage.Length > 0)
        {
            query = query.Where(v =>
                (v.OriginalLanguage == "" || ctx.SatisfiedLanguage.Contains(v.OriginalLanguage)) &&
                v.Language.All(l => ctx.SatisfiedLanguage.Contains(l) || ctx.NearLanguage.Contains(l)));
        }

        if (userEmbedding is not null)
        {
            query = query.Where(v => v.Embedding == null || v.Embedding.CosineDistance(userEmbedding) <= 1 - minSimilarity);
        }

        if (hasRelevancePreferences)
        {
            query = query.Where(v =>
                ctx.RoleQueries.Any(q => v.SearchVector.Matches(EF.Functions.WebSearchToTsQuery("cs_unaccent", q))) ||
                preferences.DesiredRoles.Any(r => EF.Functions.ILike(v.Title, "%" + r + "%")) ||
                v.IndustryGroup.Any(i => preferences.IndustryGroup.Contains(i)) ||
                v.Technologies.Any(t => preferences.Technologies.Contains(t)));
        }

        int total = await query.CountAsync();

        var scored = await ScoreQuery(query, ctx)
            .OrderByDescending(x => x.Score)
            .ThenByDescending(x => x.Vacancy.PostedAt)
            .ThenBy(x => x.Vacancy.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToArrayAsync();

        return new VacancyPage(
            [.. scored.Select(x => ToMatchedVacancy(x.Vacancy, x.SourceName, x.SourceLogoUrl, BuildMatch(x.Vacancy, x.Score, ctx)))],
            total);
    }

    public async Task<VacancyPage> GetLatestVacancies(int page)
    {
        IQueryable<Vacancy> query = db.Vacancies.Where(v => v.IsActive);
        int total = await query.CountAsync();

        var latest = await query
            .OrderByDescending(v => v.PostedAt ?? v.CreatedAt)
            .ThenBy(v => v.Id)
            .Select(v => new { Vacancy = v, SourceName = v.Source.Name, SourceLogoUrl = v.Source.LogoUrl })
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToArrayAsync();

        return new VacancyPage([.. latest.Select(x => ToMatchedVacancy(x.Vacancy, x.SourceName, x.SourceLogoUrl, null))], total);
    }

    public async Task<MatchedVacancy?> GetVacancy(Guid id)
    {
        MatchContext ctx = CreateContext(await preferencesService.GetAsync());

        var found = await ScoreQuery(db.Vacancies.Where(v => v.Id == id), ctx).FirstOrDefaultAsync();

        return found is null
            ? null
            : ToMatchedVacancy(found.Vacancy, found.SourceName, found.SourceLogoUrl, BuildMatch(found.Vacancy, found.Score, ctx));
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
            vacancy.OriginalLanguage,
            vacancy.Education,
            vacancy.IndustryGroup,
            vacancy.PostedAt,
            match);

    private static MatchInfo? BuildMatch(Vacancy vacancy, decimal score, MatchContext ctx)
    {
        if (ctx.MaxScore == 0m) return null;

        Preferences preferences = ctx.Preferences;

        int percent = Math.Clamp((int)Math.Round(score * 100m, MidpointRounding.AwayFromZero), 0, 100);

        MatchedCriterion[] criteria =
        [
            // .. Matched(vacancy.CountryCode, preferences.CountryCode, "country"),  
            .. Matched(vacancy.Seniority, preferences.Seniority, "seniority"),
            .. Matched(vacancy.EmploymentType, ctx.AcceptedEmployment, "employment-type"),
            .. Matched(vacancy.RemoteType, preferences.RemoteType, "remote-type"),
            .. Matched(vacancy.Technologies, preferences.Technologies, "technology"),
            .. Matched(vacancy.Language, ctx.SatisfiedLanguage, "language"),
            .. (vacancy.Education is { } education && ctx.SatisfiedEducation.Contains(education)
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

    private MatchContext CreateContext(Preferences preferences)
    {
        bool remoteOnly = MatchWeights.IsRemoteOnly(preferences.RemoteType);
        string[] matchingSeniority = SeniorityLevels.Matching(preferences.Seniority);
        string[] satisfiedEducation = EducationLevels.Satisfied(preferences.Education);
        var (satisfiedLanguage, nearLanguage) = LanguageLevels.Satisfied(preferences.Language);

        MatchWeights weights = (remoteOnly ? MatchWeights.RemoteOnly : MatchWeights.OtherRemoteType)
            .For(preferences, matchingSeniority, satisfiedEducation, satisfiedLanguage); //kdyz aspon jedno tak muzeme dat max bodu

        int technologiesCap = MatchWeights.TechnologiesCap(preferences.Technologies);
        decimal relevanceMax = weights.DesiredRole + weights.Industry + weights.Technologies;
        decimal fitMax = weights.Total - relevanceMax;

        return new MatchContext(
            preferences,
            weights,
            AcceptsRemote: preferences.RemoteType.Length == 0 || preferences.RemoteType.Contains("remote"),
            NormalizedCities: [.. preferences.City.Select(TextNormalizer.Normalize)],
            RoleQueries: [.. preferences.DesiredRoles.Select(r => $"\"{r}\"")],
            matchingSeniority,
            AcceptedEmployment: EmploymentTypes.Expand(preferences.EmploymentType),
            satisfiedEducation,
            satisfiedLanguage,
            nearLanguage,
            technologiesCap,
            TechnologiesWeight: MatchWeights.PerItem(weights.Technologies, technologiesCap),
            SalaryMinNormalized: preferences.SalaryMin is null
                ? 0m
                : NormalizeSalary(preferences.SalaryMin.Value, preferences.Currency ?? "EUR"),
            RelevanceBase: relevanceMax > 0 ? 0m : 1m, //kdyz nemame zadano nic z relevance tak to nema ovlivnovat result
            RelevanceDivisor: relevanceMax > 0 ? relevanceMax : 1m,
            FitBase: fitMax > 0 ? 0m : 1m,
            FitDivisor: fitMax > 0 ? fitMax : 1m);
    }

    private static IQueryable<ScoredVacancy> ScoreQuery(IQueryable<Vacancy> query, MatchContext ctx)
    {
        Preferences preferences = ctx.Preferences;
        MatchWeights weights = ctx.Weights;

        return query
            .Select(v => new
            {
                Vacancy = v,
                SourceName = v.Source.Name,
                SourceLogoUrl = v.Source.LogoUrl,
                Fit =
                    (v.CountryCode.Any(c => preferences.CountryCode.Contains(c)) ? weights.Country : 0m) +
                    (ctx.AcceptsRemote && v.RemoteType.Contains("remote") || v.City.Any(c => ctx.NormalizedCities.Contains(EF.Functions.Unaccent(c.ToLower()))) ? weights.City : 0m) +
                    (v.Seniority.Any(s => ctx.MatchingSeniority.Contains(s)) ? weights.Seniority : 0m) +
                    (v.EmploymentType.Any(e => ctx.AcceptedEmployment.Contains(e)) ? weights.EmploymentType : 0m) +
                    (v.RemoteType.Any(r => preferences.RemoteType.Contains(r)) ? weights.RemoteType : 0m) +
                    (v.Education == null || ctx.SatisfiedEducation.Contains(v.Education) ? weights.Education : 0m) +
                    (v.Language.Length == 0
                        ? (v.OriginalLanguage == "" || ctx.SatisfiedLanguage.Contains(v.OriginalLanguage) ? weights.Language : 0m)
                        : v.Language.All(l => ctx.SatisfiedLanguage.Contains(l)) ? weights.Language
                        : v.Language.Any(l => ctx.SatisfiedLanguage.Contains(l) || ctx.NearLanguage.Contains(l)) ? weights.Language * 0.5m : 0m) +
                    (v.SalaryMin != null &&
                        (v.Currency == "CZK" ? v.SalaryMin.Value * czkToEurCoeficient
                            : v.Currency == "USD" ? v.SalaryMin.Value * usdToEurCoeficient
                            : v.SalaryMin.Value) *
                        (v.SalaryUnit == "hour" ? 160m //other units to month
                            : v.SalaryUnit == "day" ? 21m
                            : v.SalaryUnit == "week" ? 4.33m
                            : v.SalaryUnit == "fortnight" ? 2.17m
                            : v.SalaryUnit == "year" ? 1m / 12m
                            : 1m) >= ctx.SalaryMinNormalized
                        ? weights.Salary
                        : 0m),
                IsForeign =
                    preferences.CountryCode.Length > 0 &&
                    v.CountryCode.Length > 0 &&
                    !v.CountryCode.Any(c => preferences.CountryCode.Contains(c)),
                Relevance =
                    (v.IndustryGroup.Any(i => preferences.IndustryGroup.Contains(i)) ? weights.Industry : 0m) +
                    (Math.Min(v.Technologies.Count(t => preferences.Technologies.Contains(t)), ctx.TechnologiesCap) * ctx.TechnologiesWeight) +
                    (preferences.DesiredRoles.Any(r => EF.Functions.ILike(v.Title, "%" + r + "%"))
                        ? weights.DesiredRole
                        : ctx.RoleQueries.Any(q => v.SearchVector.Matches(EF.Functions.WebSearchToTsQuery("cs_unaccent", q))) ? weights.DesiredRole * 0.6m : 0m)
            })
            .Select(x => new ScoredVacancy
            {
                Vacancy = x.Vacancy,
                SourceName = x.SourceName,
                SourceLogoUrl = x.SourceLogoUrl,
                Score = Math.Round(
                    (RelevanceShare * (ctx.RelevanceBase + Math.Round(x.Relevance / ctx.RelevanceDivisor, 4)) +
                     FitShare * (ctx.FitBase + Math.Round(x.Fit / ctx.FitDivisor, 4))) *
                    (x.IsForeign ? 0.5m : 1m), 4)
            });
    }

    private static decimal NormalizeSalary(decimal value, string currency) =>
        currency == "CZK" ? value * 0.089m : currency == "USD" ? value * usdToEurCoeficient : value;
}
