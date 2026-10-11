using System.Text.RegularExpressions;
using Careenix.Data.Constants;
using Careenix.Data.Entities;
using Careenix.Jobs.Common;
using Careenix.Jobs.Html;
using LanguageDetection;
using Microsoft.Extensions.Logging;

namespace Careenix.Jobs.Sources.StartupJobsCz;

public class StartupJobsCzMapper(DescriptionParser parser, ILogger<StartupJobsCzMapper> logger, LanguageDetector languageDetector)
{
    private static readonly Dictionary<string, string> CountryCodes = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Česko"] = "CZ",
        ["Slovensko"] = "SK",
        ["Polsko"] = "PL"
    };

    private static readonly Regex PostalCodePattern = new(@"^\d{3}\s?\d{2}\s+", RegexOptions.Compiled); // napr 100 00
    private static readonly Regex DistrictPattern = new(@"\s+\d+(-.*)?$", RegexOptions.Compiled); // Praha 8-Palmovka

    private static string CleanCity(string city)
    {
        var cleaned = PostalCodePattern.Replace(city, string.Empty);
        cleaned = DistrictPattern.Replace(cleaned, string.Empty).Trim();

        var parts = cleaned.Split('-', 2); //Kolín-Kolín

        return parts.Length == 2 && parts[1].StartsWith(parts[0], StringComparison.OrdinalIgnoreCase)
            ? parts[0]
            : cleaned;
    }

    private static (string? Country, string? City) ParseLocation(string location)
    {
        var parts = location.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length == 0)
            return (null, null);

        var country = CountryCodes.GetValueOrDefault(parts[^1]);
        return parts.Length == 1 ? (country, null) : (country, CleanCity(parts[^2]));
    }

    public Vacancy? Map(StartupJobsCzOffer offer, DateTime? lastRunAt)
    {
        if (lastRunAt is not null && offer.UpdatedAt <= lastRunAt)
        {
            return null;
        }

        var parsed = parser.Parse(offer.DescriptionHtml);

        List<string> cities = [];
        List<string> countries = [];

        foreach (var location in offer.Cities ?? [])
        {
            var (country, city) = ParseLocation(location);

            if (country is null)
                logger.LogWarning("Unrecognized startupjobs.cz location: {Location}", location);
            else if (!countries.Contains(country))
                countries.Add(country);

            if (!string.IsNullOrWhiteSpace(city) && !cities.Contains(city))
                cities.Add(city);
        }

        var salary = offer.Salary;
        var currency = CurrencyParser.Parse(salary?.Currency);
        var unit = salary?.Unit?.ToLowerInvariant();

        if (unit is not null && !SalaryAmountParser.KnownUnits.Contains(unit))
        {
            logger.LogWarning("Unknown salary unit in: {Salary}", salary?.Text);
            unit = null;
        }

        if (!string.IsNullOrWhiteSpace(salary?.Currency) && currency is null)
            logger.LogWarning("Unknown currency in salary: {Salary}", salary.Text);

        return new Vacancy
        {
            SourceKey = VacancySources.StartupJobsCz.Key,
            ExternalId = offer.Id,
            ExternalUrl = offer.Url,
            Title = GenderMarkerRemover.Remove(offer.Title),
            DescriptionText = parsed.PlainText,
            City = cities.ToArray(),
            CountryCode = countries.ToArray(),
            LocationRaw = offer.Cities is { Length: > 0 } ? string.Join("; ", offer.Cities) : null,
            Company = offer.Company?.Name,
            CompanyLogoUrl = offer.Company?.LogoUrl,
            DedupHash = DedupHasher.Build(offer.Company?.Name, offer.Title, cities.FirstOrDefault()),
            EmploymentType = TitleKeywordExtractor.ApplyEmploymentType(offer.Title, []),
            Seniority = TitleKeywordExtractor.ApplySeniority(offer.Title, []),
            SalaryMin = salary?.Min,
            SalaryMax = salary?.Max,
            SalaryUnit = unit,
            Currency = currency?.ToString(),
            OriginalLanguage = languageDetector.DetectOrEmpty(parsed.PlainText),
            PostedAt = offer.PublishedAt.UtcDateTime,
            IsActive = true
        };
    }
}
