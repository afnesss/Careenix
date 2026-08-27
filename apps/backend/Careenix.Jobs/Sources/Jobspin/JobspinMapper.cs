using Careenix.Data.Entities;
using Careenix.Jobs.Common;
using Careenix.Jobs.Html;

namespace Careenix.Jobs.Sources.Jobspin;

public class JobspinMapper(DescriptionParser parser)
{

  private static (string Country, string? City) ParseLocation(string? location)
  {
    if (string.IsNullOrWhiteSpace(location)) return ("CZ", null);

    var parts = location.Split(" - ", 2, StringSplitOptions.TrimEntries);

    if (parts.Length == 1) return ("CZ", parts[0]);

    var country = parts[0] switch
    {
      "Czech" => "CZ",
      "Slovakia" => "SK",
      _ => parts[0]
    };

    return (country, parts[1]);
  }
  public Vacancy Map(JobspinOffer offer)
  {
    var parsed = parser.Parse(offer.ContentHtml);

    var (country, city) = ParseLocation(offer.Location);

    return new Vacancy
    {
      SourceKey = JobspinConstants.SourceKey,
      ExternalId = offer.Guid,
      ExternalUrl = offer.Link,
      Title = offer.Title,
      DescriptionBlocks = parsed.Blocks,
      DescriptionText = parsed.PlainText,
      City = city,
      Country = country,
      Company = offer.Company,
      DedupHash = DedupHasher.Build(offer.Company, offer.Title, city),
      Language = "en",
      PostedAt = offer.PubDate.UtcDateTime,
    };
  }
}