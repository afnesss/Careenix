using Careenix.Data;
using Careenix.Data.Constants;
using Careenix.Jobs.Common;
using Careenix.Jobs.Extensions;
using Microsoft.Extensions.Logging;

namespace Careenix.Jobs.Sources.Himalayas;

public class HimalayasScraper(
    HimalayasClient _client,
    HimalayasMapper _mapper,
    CareenixDbContext _db,
    ILogger<HimalayasScraper> _logger
) : IVacancyScraper
{
  private static readonly SemaphoreSlim Gate = new(1, 1);

  public string SourceKey => VacancySources.Himalayas.Key;

  public async Task<ScrapeResult> RunAsync(CancellationToken ct)
  {
    if (!await Gate.WaitAsync(0, ct))
    {
      _logger.LogWarning("Himalayas scrape already running, skipping");
      return new ScrapeResult(0, 0, 0);
    }

    try
    {
      string[] countries = ["Czechia"];
      var runStartedAt = DateTime.UtcNow;

      var result = await FeedScraper.RunAsync(
          countries,
          (country, token) => _client.GetFeedAsync(token, country),
          _mapper.Map,
          _db,
          _logger,
          SourceKey,
          "Himalayas",
          ct);

      await _db.DeactivateUnseenAsync(SourceKey, runStartedAt, null, result.Seen, _logger, ct);

      return result;
    }
    finally
    {
      Gate.Release();
    }
  }
}
