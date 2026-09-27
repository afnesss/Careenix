using Careenix.Data.Constants;
using Careenix.Data.Entities;
using Careenix.Jobs.Common;
using Careenix.Jobs.Enums;
using Careenix.Jobs.Extensions;

namespace Careenix.Jobs.Sources.CoolJobs;

public class CoolJobsMapper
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

        return percent switch
        {
            <= 5 => ["on-site"],
            <= 40 => ["on-site", "hybrid"],
            <= 60 => ["hybrid"],
            <= 95 => ["remote", "hybrid"],
            _ => ["remote"]
        };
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
            Title = offer.Title ?? string.Empty,

            DedupHash = DedupHasher.Build(null, offer.Title, offer.Location),

            Category = string.IsNullOrWhiteSpace(offer.Slug)
                ? [(offer.Title ?? string.Empty).ToLowerInvariant()]
                : [offer.Slug.Replace('-', ' ').ToLowerInvariant(), (offer.Title ?? string.Empty).ToLowerInvariant()],

            //country code, city will be saved from ai, because here are no pattern in locations
            LocationRaw = offer.Location,

            EmploymentType = ParseEmploymentType(offer.EmploymentType) is { } employmentType
                ? [employmentType.ToKebabCase()]
                : [],

            RemoteType = ParseRemoteType(offer.HomeOfficeProcents),

            SalaryMin = salaryMin,
            SalaryMax = salaryMax,
            Currency = currency,
            SalaryUnit = "month",
            IsActive = isActive ?? true
        };
    }

}
