

using Careenix.Data;
using Careenix.Data.Entities;
using Careenix.Jobs.Common;
using Microsoft.EntityFrameworkCore;

namespace Careenix.Jobs.Sources.Jobspin;

public class JobspinScraper(
    JobspinClient _client,
    JobspinReader _reader,
    JobspinMapper _mapper,
    CareenixDbContext _db
) : IVacancyScraper
{
  public string SourceKey => JobspinConstants.SourceKey;

  public async Task<ScrapeResult> RunAsync(CancellationToken ct)
  {
    int seen = 0, added = 0, updated = 0;

    var offers = await _client.GetFeedAsync(ct);

    foreach (var offer in _reader.ReadJobspinOffers(offers))
    {
      seen++;

      Vacancy incoming = _mapper.Map(offer);

      Vacancy? existing = await _db.Vacancies.FirstOrDefaultAsync(v => v.ExternalId == incoming.ExternalId && v.SourceKey == incoming.SourceKey, ct);

      if (existing is null)
      {
        _db.Vacancies.Add(incoming);
        added++;
      }
      else
      {
        existing.Title = incoming.Title;
        existing.DescriptionBlocks = incoming.DescriptionBlocks;
        existing.DescriptionText = incoming.DescriptionText;
        existing.ExternalUrl = incoming.ExternalUrl;
        existing.UpdatedAt = DateTime.UtcNow;
        updated++;
      }
    }

    await _db.SaveChangesAsync(ct);

    return new ScrapeResult(seen, added, updated);
  }
}