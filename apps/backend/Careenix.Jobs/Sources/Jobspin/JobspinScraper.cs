

using Careenix.Data;
using Careenix.Data.Constants;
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
  private static readonly SemaphoreSlim Gate = new(1, 1); //only one process can run

  public string SourceKey => VacancySources.Jobspin.Key;

  public async Task<ScrapeResult> RunAsync(CancellationToken ct)
  {
    if (!await Gate.WaitAsync(0, ct))
    {
      return new ScrapeResult(0, 0, 0);
    }

    try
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
          existing.ExternalUrl = incoming.ExternalUrl;
          existing.DescriptionBlocks = incoming.DescriptionBlocks;
          existing.DescriptionText = incoming.DescriptionText;
          existing.Company = incoming.Company;
          existing.LocationRaw = incoming.LocationRaw;
          existing.Language = incoming.Language;

          existing.City = incoming.City ?? existing.City;
          existing.CountryCode = incoming.CountryCode ?? existing.CountryCode;

          existing.DedupHash = incoming.DedupHash;
          existing.PostedAt = incoming.PostedAt;
          existing.IsActive = true;
          existing.UpdatedAt = DateTime.UtcNow;
          updated++;
        }
      }

      await _db.SaveChangesAsync(ct);

      return new ScrapeResult(seen, added, updated);
    }
    finally
    {
      Gate.Release();
    }
  }
}