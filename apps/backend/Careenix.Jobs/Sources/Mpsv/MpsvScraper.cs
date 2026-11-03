using Careenix.Data;
using Careenix.Data.Constants;
using Careenix.Jobs.Common;
using Careenix.Jobs.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Careenix.Jobs.Sources.Mpsv;

public class MpsvScraper(
    MpsvClient _client,
    MpsvCodelistProvider _codelists,
    MpsvMapper _mapper,
    CareenixDbContext _db,
    ILogger<MpsvScraper> _logger
) : IVacancyScraper
{
  private static readonly SemaphoreSlim Gate = new(1, 1);

  public string SourceKey => VacancySources.Mpsv.Key;

  public async Task<ScrapeResult> RunAsync(CancellationToken ct)
  {
    if (!await Gate.WaitAsync(0, ct))
    {
      _logger.LogWarning("MPSV scrape already running, skipping");
      return new ScrapeResult(0, 0, 0);
    }

    try
    {
      var lastRunAt = await _db.VacancySources
          .Where(s => s.Key == SourceKey)
          .Select(s => s.LastRunAt)
          .FirstOrDefaultAsync(ct);

      await _codelists.PreloadAsync(ct);

      var feedIds = new HashSet<string>();

      var result = await FeedScraper.RunAsync(
          token => _client.GetFeedAsync(token),
          offer =>
          {
            if (!string.IsNullOrWhiteSpace(offer.ReferencniCislo))
            {
              feedIds.Add(offer.ReferencniCislo);
            }
            return _mapper.Map(offer, lastRunAt, _codelists);
          },
          _db,
          _logger,
          SourceKey,
          "MPSV",
          ct);

      int deactivated = await _db.DeactivateMissingAsync(SourceKey, feedIds, _logger, ct);
      _logger.LogInformation("MPSV: deactivated {Deactivated} vacancies missing from feed", deactivated);

      return result;
    }
    finally
    {
      Gate.Release();
    }
  }
}
