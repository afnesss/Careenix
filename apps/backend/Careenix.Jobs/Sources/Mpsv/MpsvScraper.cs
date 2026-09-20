using Careenix.Data;
using Careenix.Data.Constants;
using Careenix.Jobs.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Careenix.Jobs.Sources.Mpsv;

public class MpsvScraper(
    MpsvClient _client,
    MpsvCodelistProvider _codelists,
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

      var mapper = new MpsvMapper(_codelists, lastRunAt);

      return await CountryLoopScraper.RunAsync(
          ["cz"],
          (code, token) => _client.GetFeedAsync(token),
          mapper.Map,
          _db,
          _logger,
          SourceKey,
          "MPSV",
          ct);
    }
    finally
    {
      Gate.Release();
    }
  }
}
