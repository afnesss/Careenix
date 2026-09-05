

using Careenix.Data;
using Careenix.Data.Constants;
using Careenix.Data.Entities;
using Careenix.Jobs.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Careenix.Jobs.Sources.Startupjobs;

public class StartupjobsScraper(
    StartupjobsClient _client,
    StartupjobsMapper _mapper,
    CareenixDbContext _db,
    ILogger<StartupjobsScraper> _logger
) : IVacancyScraper
{

  private static readonly SemaphoreSlim Gate = new(1, 1);

  public string SourceKey => VacancySources.StartupJobs.Key;

  public async Task<ScrapeResult> RunAsync(CancellationToken ct)
  {
    if (!await Gate.WaitAsync(0, ct))
    {
      _logger.LogWarning("startup.jobs scrape already running, skipping");
      return new ScrapeResult(0, 0, 0);
    }

    try
    {
      string[] codes = ["de", "pl", "at"];

      int seen = 0, added = 0, updated = 0;
      var seenIds = new HashSet<string>();

      foreach (string code in codes)
      {
        var offers = await _client.GetFeedAsync(ct, code);

        foreach (var offer in offers)
        {
          seen++;

          Vacancy incoming = _mapper.Map(offer);

          if (!seenIds.Add(incoming.ExternalId))
          {
            continue;
          }

          Vacancy? existing = await _db.Vacancies.FirstOrDefaultAsync(v => v.ExternalId == incoming.ExternalId && v.SourceKey == incoming.SourceKey, ct);

          if (existing is null)
          {
            _db.Vacancies.Add(incoming);
            added++;
          }
          else
          {
            existing.UpdateFrom(incoming);
            updated++;
          }

          if (seen % VacancySources.SaveBatchSize == 0)
          {
            await _db.SaveChangesAsync(ct);
          }
        }

        await _db.SaveChangesAsync(ct);

        _logger.LogInformation("{Country}: saved. running totals seen={Seen} added={Added} updated={Updated}",
            code, seen, added, updated);


      }
      _logger.LogInformation("startup.jobs finished: seen={Seen} added={Added} updated={Updated} unique={Unique}",
          seen, added, updated, seenIds.Count);

      return new ScrapeResult(seen, added, updated);
    }
    finally
    {
      Gate.Release();
    }
  }

}