using Careenix.Data.Constants;
using Careenix.Data.Entities;
using Careenix.Jobs.Common;
using Careenix.Jobs.Enums;
using Careenix.Jobs.Extensions;
using LanguageDetection;

namespace Careenix.Jobs.Sources.CoolJobs;

public class CoolJobsMapper(LanguageDetector languageDetector)
{
    private static VacancyEmploymentType? ParseEmploymentType(string? rawEmploymentType)
    {
        if (string.IsNullOrWhiteSpace(rawEmploymentType))
        {
            return null;
        }

        var lower = rawEmploymentType.ToLowerInvariant();

        if (lower.Contains("hpp"))
        {
            return VacancyEmploymentType.FullTimeHpp;
        }

        if (lower.Contains("kontrakt"))
        {
            return VacancyEmploymentType.Contract;
        }

        return null;
    }

    private static string[] ParseRemoteType(string? homeOfficeProcents)
    {
        if (string.IsNullOrWhiteSpace(homeOfficeProcents))
        {
            return [];
        }

        var digits = new string(homeOfficeProcents.Where(char.IsDigit).ToArray());

        if (!int.TryParse(digits, out var percent))
        {
            return [];
        }

        VacancyRemoteType[] types = percent switch
        {
            <= 5 => [VacancyRemoteType.OnSite],
            <= 40 => [VacancyRemoteType.OnSite, VacancyRemoteType.Hybrid],
            <= 60 => [VacancyRemoteType.Hybrid],
            <= 95 => [VacancyRemoteType.Remote, VacancyRemoteType.Hybrid],
            _ => [VacancyRemoteType.Remote]
        };

        return [.. types.Select(t => t.ToKebabCase())];
    }

    public Vacancy Map(CoolJobsOffer offer, bool? isActive = null)
    {
        var (salaryMin, salaryMax) = SalaryAmountParser.ParseRange(offer.Salary);
        var currency = CurrencyParser.Parse(offer.Salary);

        return new Vacancy
        {
            SourceKey = VacancySources.CoolJobs.Key,
            ExternalId = offer.Id ?? string.Empty,
            ExternalUrl = offer.ExternalUrl ?? string.Empty,
            Title = GenderMarkerRemover.Remove(offer.Title),

            DedupHash = DedupHasher.Build(null, offer.Title, offer.Location),

            Category = string.IsNullOrWhiteSpace(offer.Slug)
                ? [(offer.Title ?? string.Empty).ToLowerInvariant()]
                : [offer.Slug.Replace('-', ' ').ToLowerInvariant(), (offer.Title ?? string.Empty).ToLowerInvariant()],

            //country code, city will be saved from ai, because here are no pattern in locations
            LocationRaw = offer.Location,

            EmploymentType = TitleKeywordExtractor.ApplyEmploymentType(offer.Title ?? string.Empty,
                ParseEmploymentType(offer.EmploymentType) is { } employmentType
                ? [employmentType.ToKebabCase()]
                : []),

            OriginalLanguage = languageDetector.DetectOrEmpty(offer.Title),
            Seniority = TitleKeywordExtractor.ApplySeniority(offer.Title ?? string.Empty, []),
            RemoteType = ParseRemoteType(offer.HomeOfficeProcents),

            SalaryMin = salaryMin,
            SalaryMax = salaryMax,
            Currency = currency?.ToString(),
            SalaryUnit = "month",
            IsActive = isActive ?? true
        };
    }

}
