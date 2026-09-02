using Careenix.Data.Constants;
using Microsoft.Extensions.Logging;
using Careenix.Jobs.Html;
using Careenix.Data.Entities;
using Careenix.Jobs.Common;
using System.Text.RegularExpressions;

namespace Careenix.Jobs.Sources.Startupjobs;

public class StartupjobsMapper(DescriptionParser parser, ILogger<StartupjobsMapper> logger)
{

  private static readonly Regex UnitPattern = new(@"\bper\s+(\w+)", RegexOptions.IgnoreCase | RegexOptions.Compiled);
  // \b - start of the word , s+ - spaces, (\w+) - group after per, RegexOptions.Compiled - for better speed
  private static readonly Regex NumberPattern = new(@"\d[\d.,\s]*\d|\d", RegexOptions.Compiled);

  private static readonly string[] KnownUnits = ["year", "month", "week", "day", "hour"];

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
    return KnownUnits.Contains(unit) ? unit : null;
  }

  private static (int? Min, int? Max) ParseSalaryRange(string? salary)
  {
    if (string.IsNullOrWhiteSpace(salary))
    {
      return (null, null);
    }

    var numbers = NumberPattern.Matches(salary)
        .Select(m => new string(m.Value.Where(char.IsDigit).ToArray()))
        .Select(digits => int.TryParse(digits, out var n) ? n : (int?)null)
        .Where(n => n is not null)
        .Select(n => n!.Value)
        .ToArray();

    return numbers.Length switch
    {
      0 => (null, null),
      1 => (numbers[0], null),
      _ => (numbers[0], numbers[1])
    };
  }
  public Vacancy Map(StartupjobsOffer offer)
  {
    var parsed = parser.Parse(offer.DescriptionHtml);

    var (salaryMin, salaryMax) = ParseSalaryRange(offer.Salary);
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

    if (location?.City?.Length > 100)
      logger.LogWarning("Long city ({Len}): {City}", location.City.Length, location.City);

    foreach (var c in offer.Roles?.Select(r => r.Title) ?? [])
      if (c.Length > 100)
        logger.LogWarning("Long category ({Len}): {Category}", c.Length, c);

    return new Vacancy
    {
      SourceKey = VacancySources.StartupJobs.Key,
      ExternalId = offer.Id.ToString(),
      ExternalUrl = offer.Url,
      Title = offer.Title,
      DescriptionBlocks = parsed.Blocks,
      DescriptionText = parsed.PlainText,
      City = location?.City,
      CountryCode = location?.CountryCode,
      LocationRaw = location is null ? null : $"{location.City}, {location.Country}",
      Company = offer.Company?.Name,
      CompanyLogoUrl = offer.Company?.LogoUrl,
      CompanyWebsiteUrl = offer.Company?.WebsiteUrl,
      DedupHash = DedupHasher.Build(offer.Company?.Slug, offer.Title, location?.City),
      Category = offer.Roles?.Select(r => r.Title).ToArray<string>() ?? [],
      EmploymentType = string.IsNullOrWhiteSpace(offer.EmploymentType)
        ? []
        : [offer.EmploymentType],
      SalaryMin = salaryMin,
      SalaryMax = salaryMax,
      SalaryUnit = unit,
      Currency = currency,
      RemoteType = string.IsNullOrWhiteSpace(offer.WorkplaceType) ? [] : [offer.WorkplaceType],
      PostedAt = offer.PublishedAt.UtcDateTime,
    };
  }
}