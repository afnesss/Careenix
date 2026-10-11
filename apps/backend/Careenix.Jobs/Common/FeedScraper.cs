using Careenix.Data;
using Careenix.Data.Constants;
using Careenix.Data.Entities;
using Careenix.Jobs.Extensions;
using Microsoft.Extensions.Logging;

namespace Careenix.Jobs.Common;

public static class FeedScraper
{
  private const string AllLabel = "all";

  public static Task<ScrapeResult> RunAsync<TOffer>(
      Func<CancellationToken, IAsyncEnumerable<TOffer[]>> getFeed,
      Func<TOffer, Vacancy?> map,
      CareenixDbContext db,
      ILogger logger,
      string sourceKey,
      string sourceName,
      CancellationToken ct) =>
    RunAsync([AllLabel], (_, token) => getFeed(token), map, db, logger, sourceKey, sourceName, ct);

  public static async Task<ScrapeResult> RunAsync<TOffer>(
      string[] codes,
      Func<string, CancellationToken, IAsyncEnumerable<TOffer[]>> getFeed,
      Func<TOffer, Vacancy?> map,
      CareenixDbContext db,
      ILogger logger,
      string sourceKey,
      string sourceName,
      CancellationToken ct)
  {
    int seen = 0, added = 0, updated = 0, skipped = 0;
    var seenIds = new HashSet<string>();

    try
    {
      foreach (var code in codes)
      {
        await foreach (var page in getFeed(code, ct))
        {
          foreach (var offer in page)
          {
            seen++;

            Vacancy? incoming = map(offer);

            if (incoming is null)
            {
              skipped++;
              continue;
            }

            if (!seenIds.Add(incoming.ExternalId))
            {
              continue;
            }

            bool? wasAdded = await db.UpsertAsync(incoming, ct);
            if (wasAdded == true) added++;
            else if (wasAdded == false) updated++;
            else skipped++;

            if (seen % VacancySources.SaveBatchSize == 0)
            {
              await db.SaveChangesAsync(ct);
            }
          }
        }

        await db.SaveChangesAsync(ct);

        logger.LogInformation(
            "{Source}/{Code}: saved. running totals seen={Seen} added={Added} updated={Updated} skipped={Skipped}",
            sourceName, code, seen, added, updated, skipped);
      }

      await db.UpdateStatsAsync(sourceKey, seen, error: null, ct);
    }
    catch (Exception ex)
    {
      await db.UpdateStatsAsync(sourceKey, seen, error: ex.Message, ct);
      throw;
    }

    logger.LogInformation(
        "{Source} finished: seen={Seen} added={Added} updated={Updated} skipped={Skipped} unique={Unique}",
        sourceName, seen, added, updated, skipped, seenIds.Count);

    return new ScrapeResult(seen, added, updated, skipped);
  }
}
