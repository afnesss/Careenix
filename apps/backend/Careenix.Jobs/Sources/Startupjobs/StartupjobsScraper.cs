using Careenix.Data;
using Careenix.Data.Constants;
using Careenix.Jobs.Common;
using Careenix.Jobs.Extensions;
using Microsoft.Extensions.Logging;
using System.Runtime.CompilerServices;

namespace Careenix.Jobs.Sources.Startupjobs;

public class StartupjobsScraper(
    StartupjobsClient _client,
    StartupjobsMapper _mapper,
    CareenixDbContext _db,
    ILogger<StartupjobsScraper> _logger
) : IVacancyScraper
{
  private static readonly SemaphoreSlim Gate = new(1, 1);

  public const int FeedWindowDays = 13;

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
      var runStartedAt = DateTime.UtcNow;

      var result = await FeedScraper.RunAsync(
          VacancySources.StartupJobs.AllowedCountries.ToArray(),
          GetFeedPages,
          _mapper.Map,
          _db,
          _logger,
          SourceKey,
          "startup.jobs",
          ct);

      await _db.DeactivateUnseenAsync(SourceKey, runStartedAt, DateTime.UtcNow.AddDays(-FeedWindowDays), result.Seen, _logger, ct);

      return result;
    }
    finally
    {
      Gate.Release();
    }
  }

  private async IAsyncEnumerable<StartupjobsOffer[]> GetFeedPages(string code, [EnumeratorCancellation] CancellationToken ct)
  {
    yield return await _client.GetFeedAsync(VacancySources.StartupJobs.ApiUrl, code, ct);
  }
}