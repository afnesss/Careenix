using Careenix.Data.Constants;
using Careenix.Data.Entities;
using Careenix.Jobs.Common;
using Careenix.Jobs.Html;
using LanguageDetection;
using Microsoft.Extensions.Logging;

namespace Careenix.Jobs.Sources.Jobspin;

public class JobspinMapper(DescriptionParser parser, ILogger<JobspinMapper> logger, LanguageDetector languageDetector)
{
  private const string CityPrefix = "City of ";

  private static string CleanCity(string city) =>
      city.StartsWith(CityPrefix, StringComparison.OrdinalIgnoreCase)
          ? city[CityPrefix.Length..]
          : city;

  private static (string? Country, string? City) ParseLocation(string? location)
  {
    if (string.IsNullOrWhiteSpace(location))
    {
      return ("CZ", null);
    }

    var parts = location.Split(" - ", 2, StringSplitOptions.TrimEntries);

    if (parts.Length == 1)
    {
      return ("CZ", CleanCity(parts[0]));
    }

    var country = parts[0] switch
    {
      "Czech" => "CZ",
      "Slovakia" => "SK",
      _ => null
    };

    return (country, CleanCity(parts[1]));
  }
  public Vacancy Map(JobspinOffer offer)
  {
    var parsed = parser.Parse(offer.ContentHtml);

    var (country, city) = ParseLocation(offer.Location);

    if (country is null)
    {
      logger.LogWarning("Unrecognized jobspin location: {Location}", offer.Location);
    }

    return new Vacancy
    {
      SourceKey = VacancySources.Jobspin.Key,
      ExternalId = offer.Guid,
      ExternalUrl = offer.Link,
      Title = GenderMarkerRemover.Remove(offer.Title),
      DescriptionBlocks = parsed.Blocks,
      DescriptionText = parsed.PlainText,
      City = city is null ? [] : [city],
      CountryCode = country is null ? [] : [country],
      LocationRaw = offer.Location,
      Company = offer.Company,
      CompanyLogoUrl = offer.CompanyLogoUrl,
      DedupHash = DedupHasher.Build(offer.Company, offer.Title, city),
      EmploymentType = TitleKeywordExtractor.ApplyEmploymentType(offer.Title, []),
      Seniority = TitleKeywordExtractor.ApplySeniority(offer.Title, []),
      OriginalLanguage = languageDetector.DetectOrEmpty(parsed.PlainText),
      PostedAt = offer.PubDate.UtcDateTime,
      IsActive = true
    };
  }
}
