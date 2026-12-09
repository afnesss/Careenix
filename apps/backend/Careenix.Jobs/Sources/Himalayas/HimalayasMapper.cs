using Careenix.Data.Constants;
using Careenix.Data.Extentions;
using Careenix.Data.Enums;
using Microsoft.Extensions.Logging;
using Careenix.Jobs.Html;
using Careenix.Data.Entities;
using Careenix.Jobs.Common;
using Careenix.Jobs.Enums;
using System.Text.RegularExpressions;
using LanguageDetection;

namespace Careenix.Jobs.Sources.Himalayas;

public class HimalayasMapper(DescriptionParser parser, ILogger<HimalayasMapper> logger, LanguageDetector languageDetector)
{
    private static readonly Dictionary<string, VacancySeniority> SeniorityMap = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Entry-level"] = VacancySeniority.Junior,
        ["Mid-level"] = VacancySeniority.Middle,
        ["Senior"] = VacancySeniority.Senior,
        ["Manager"] = VacancySeniority.Lead,
        ["Director"] = VacancySeniority.Head,
        ["Executive"] = VacancySeniority.Head
    };

    private static readonly Dictionary<string, VacancyEmploymentType> EmploymentTypeMap = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Full Time"] = VacancyEmploymentType.FullTime,
        ["Full-time"] = VacancyEmploymentType.FullTime,
        ["Part Time"] = VacancyEmploymentType.PartTime,
        ["Part-time"] = VacancyEmploymentType.PartTime,
        ["Contractor"] = VacancyEmploymentType.Contract,
        ["Contract"] = VacancyEmploymentType.Contract,
        ["Intern"] = VacancyEmploymentType.Internship,
        ["Freelance"] = VacancyEmploymentType.Freelance,
        ["Temporary"] = VacancyEmploymentType.Temporary,
        ["Volunteer"] = VacancyEmploymentType.Volunteer
    };

    private static readonly Regex OriginallyPostedOnPattern = new(
        @"<p>\s*Originally posted on\s*<a[^>]*>.*?</a>\s*</p>",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private string[] MapEmploymentType(string? employmentType)
    {
        if (string.IsNullOrWhiteSpace(employmentType))
        {
            return [];
        }
        if (EmploymentTypeMap.TryGetValue(employmentType, out var mapped))
        {
            return [mapped.ToKebabCase()];
        }
        logger.LogWarning("Unrecognized Himalayas employment type: {EmploymentType}", employmentType);
        return [];
    }
    private string[] MapSeniority(string[] seniority)
    {
        var result = new List<string>();
        foreach (var s in seniority)
        {
            if (SeniorityMap.TryGetValue(s, out var level))
            {
                result.Add(level.ToString().ToLowerInvariant());
            }
            else
            {
                logger.LogWarning("Unrecognized Himalayas seniority: {Seniority}", s);
            }
        }
        return [.. result.Distinct()];
    }

    public Vacancy Map(HimalayasOffer offer)
    {
        var description = offer.Description is null ? null : OriginallyPostedOnPattern.Replace(offer.Description, string.Empty);

        var parsed = parser.Parse(description);

        return new Vacancy
        {
            SourceKey = VacancySources.Himalayas.Key,
            ExternalId = offer.Guid,
            ExternalUrl = offer.Guid, // guid and applicatio link were the same
            Title = GenderMarkerRemover.Remove(offer.Title),
            DescriptionBlocks = parsed.Blocks,
            DescriptionText = parsed.PlainText,
            Company = offer.CompanyName,
            CompanyExternalId = offer.CompanySlug,
            CompanyLogoUrl = offer.CompanyLogo,
            DedupHash = DedupHasher.Build(offer.CompanySlug, offer.Title, "Global"),
            Category = [.. offer.ParentCategories.Select(c => c.Replace('-', ' ')
                .ToLowerInvariant()), .. offer.Categories.Select(c => c.Replace('-', ' ').ToLowerInvariant())],
            EmploymentType = TitleKeywordExtractor.ApplyEmploymentType(offer.Title, MapEmploymentType(offer.EmploymentType)),
            SalaryMin = offer.MinSalary,
            SalaryMax = offer.MaxSalary,
            SalaryUnit = offer.SalaryPeriod switch
            {
                "annual" => "year",
                { } period when period.EndsWith("ly") => period[..^2],
                _ => null
            },
            Seniority = TitleKeywordExtractor.ApplySeniority(offer.Title, MapSeniority(offer.Seniority)),
            Currency = offer.Currency,
            OriginalLanguage = languageDetector.DetectOrEmpty(parsed.PlainText),
            RemoteType = [VacancyRemoteType.Remote.ToKebabCase()],
            PostedAt = DateTimeOffset.FromUnixTimeSeconds(offer.PubDate).UtcDateTime,
            IsActive = offer.ExpiryDate is null || DateTimeOffset.FromUnixTimeSeconds(offer.ExpiryDate.Value).UtcDateTime > DateTime.UtcNow
        };
    }
}