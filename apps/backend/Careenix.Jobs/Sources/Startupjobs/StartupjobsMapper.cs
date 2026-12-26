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

namespace Careenix.Jobs.Sources.Startupjobs;

public class StartupjobsMapper(DescriptionParser parser, ILogger<StartupjobsMapper> logger, LanguageDetector languageDetector)
{
  private static readonly Dictionary<string, VacancyEmploymentType> EmploymentTypeMap = new(StringComparer.OrdinalIgnoreCase)
  {
    ["full-time"] = VacancyEmploymentType.FullTime,
    ["part-time"] = VacancyEmploymentType.PartTime,
    ["contract"] = VacancyEmploymentType.Contract,
    ["contractor"] = VacancyEmploymentType.Contract,
    ["internship"] = VacancyEmploymentType.Internship,
    ["freelance"] = VacancyEmploymentType.Freelance,
    ["temporary"] = VacancyEmploymentType.Temporary
  };

  private static readonly Dictionary<string, VacancyRemoteType> RemoteTypeMap = new(StringComparer.OrdinalIgnoreCase)
  {
    ["on-site"] = VacancyRemoteType.OnSite,
    ["hybrid"] = VacancyRemoteType.Hybrid,
    ["remote"] = VacancyRemoteType.Remote
  };

  private static readonly Regex UnitPattern = new(@"\bper\s+(\w+)", RegexOptions.IgnoreCase | RegexOptions.Compiled);
  // \b - start of the word , s+ - spaces, (\w+) - group after per, RegexOptions.Compiled - for better speed

  private static string? ParseSalaryUnit(string? salary)
  {
    if (string.IsNullOrWhiteSpace(salary))
    {
      return null;
    }

    var match = UnitPattern.Match(salary);
    if (!match.Success)
    {
      return null;
    }

    var unit = match.Groups[1].Value.ToLowerInvariant();
    return SalaryAmountParser.KnownUnits.Contains(unit) ? unit : null;
  }

  public Vacancy Map(StartupjobsOffer offer)
  {
    var parsed = parser.Parse(offer.DescriptionHtml);

    var (salaryMin, salaryMax) = SalaryAmountParser.ParseRange(offer.Salary);
    var location = offer.Location;

    var currency = CurrencyParser.Parse(offer.Salary);
    var unit = ParseSalaryUnit(offer.Salary);

    if (!string.IsNullOrWhiteSpace(offer.Salary))
    {
      if (currency is null)
        logger.LogWarning("Unknown currency in salary: {Salary}", offer.Salary);

      if (unit is null)
        logger.LogWarning("Unknown salary unit in: {Salary}", offer.Salary);
    }

    return new Vacancy
    {
      SourceKey = VacancySources.StartupJobs.Key,
      ExternalId = offer.Id.ToString(),
      ExternalUrl = offer.Url,
      Title = GenderMarkerRemover.Remove(offer.Title),
      DescriptionBlocks = parsed.Blocks,
      DescriptionText = parsed.PlainText,
      City = string.IsNullOrWhiteSpace(location?.City) ? [] : [location.City],
      CountryCode = string.IsNullOrWhiteSpace(location?.CountryCode) ? [] : [location.CountryCode],
      LocationRaw = location is null ? null : string.IsNullOrWhiteSpace(location.City)
          ? $"{location.Country}" : $"{location.City}, {location.Country}",
      Company = offer.Company?.Name,
      CompanyExternalId = offer.Company?.Slug,
      CompanyLogoUrl = offer.Company?.LogoUrl,
      CompanyWebsiteUrl = offer.Company?.WebsiteUrl,
      DedupHash = DedupHasher.Build(offer.Company?.Slug, offer.Title, location?.City),
      Category = offer.Roles?.Select(r => r.Title.ToLowerInvariant()).ToArray<string>() ?? [],
      EmploymentType = TitleKeywordExtractor.ApplyEmploymentType(offer.Title,
        !string.IsNullOrWhiteSpace(offer.EmploymentType) && EmploymentTypeMap.TryGetValue(offer.EmploymentType, out var employmentType)
        ? [employmentType.ToKebabCase()]
        : []),
      Seniority = TitleKeywordExtractor.ApplySeniority(offer.Title, []),
      SalaryMin = salaryMin,
      SalaryMax = salaryMax,
      SalaryUnit = unit,
      Currency = currency?.ToString(),
      OriginalLanguage = languageDetector.DetectOrEmpty(parsed.PlainText),
      RemoteType = !string.IsNullOrWhiteSpace(offer.WorkplaceType) && RemoteTypeMap.TryGetValue(offer.WorkplaceType, out var remoteType)
        ? [remoteType.ToKebabCase()]
        : [],
      PostedAt = offer.PublishedAt.UtcDateTime,
      IsActive = true
    };
  }
}