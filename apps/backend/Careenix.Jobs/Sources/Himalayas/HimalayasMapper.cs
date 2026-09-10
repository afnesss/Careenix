using Careenix.Data.Constants;
using Microsoft.Extensions.Logging;
using Careenix.Jobs.Html;
using Careenix.Data.Entities;
using Careenix.Jobs.Common;
using Careenix.Jobs.Enums;

namespace Careenix.Jobs.Sources.Himalayas;

public class HimalayasMapper(DescriptionParser parser, ILogger<HimalayasMapper> logger)
{
    private static readonly Dictionary<string, VacancySeniority> SeniorityMap = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Entry-level"] = VacancySeniority.Junior,
        ["Mid-level"] = VacancySeniority.Middle,
        ["Senior"] = VacancySeniority.Senior,
        ["Director"] = VacancySeniority.Head,
        ["Executive"] = VacancySeniority.Head
    };

    public Vacancy Map(HimalayasOffer offer)
    {
        var parsed = parser.Parse(offer.Description);

        return new Vacancy
        {
            SourceKey = VacancySources.Himalayas.Key,
            ExternalId = offer.Guid,
            ExternalUrl = offer.Guid, // guid and applicatio link were the same
            Title = offer.Title,
            DescriptionBlocks = parsed.Blocks,
            DescriptionText = parsed.PlainText,
            Company = offer.CompanyName,
            CompanyLogoUrl = offer.CompanyLogo,
            DedupHash = DedupHasher.Build(offer.CompanySlug, offer.Title, "Global"),
            Category = [.. offer.ParentCategories.Select(c => c.Replace('-', ' ')
                .ToLowerInvariant()), .. offer.Categories.Select(c => c.Replace('-', ' ').ToLowerInvariant())],
            EmploymentType = string.IsNullOrWhiteSpace(offer.EmploymentType)
            ? []
            : [offer.EmploymentType == "Contractor" ? "contract" : offer.EmploymentType.Replace(' ', '-').ToLowerInvariant()],
            SalaryMin = offer.MinSalary,
            SalaryMax = offer.MaxSalary,
            SalaryUnit = offer.SalaryPeriod switch
            {
                "annual" => "year",
                { } period when period.EndsWith("ly") => period[..^2],
                _ => null
            },
            Seniority = [.. offer.Seniority
                .Select(s => SeniorityMap.TryGetValue(s, out var level) ? level : (VacancySeniority?)null)
                .Where(level => level is not null)
                .Select(level => level!.Value.ToString().ToLowerInvariant())
                .Distinct()],
            Currency = offer.Currency,
            RemoteType = ["remote"],
            PostedAt = DateTimeOffset.FromUnixTimeSeconds(offer.PubDate).UtcDateTime,
            IsActive = true
        };
    }
}