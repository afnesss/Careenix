using System.Runtime.CompilerServices;
using Careenix.Data;
using Careenix.Data.Constants;
using Careenix.Jobs.Common;
using Careenix.Jobs.Extensions;
using Microsoft.Extensions.Logging;

namespace Careenix.Jobs.Sources.Jobspin;

public class JobspinScraper(
    JobspinClient _client,
    JobspinReader _reader,
    JobspinMapper _mapper,
    CareenixDbContext _db,
    ILogger<JobspinScraper> _logger
) : IVacancyScraper
{
  private static readonly SemaphoreSlim Gate = new(1, 1); //only one process can run

  public string SourceKey => VacancySources.Jobspin.Key;

  public async Task<ScrapeResult> RunAsync(CancellationToken ct)
  {
    if (!await Gate.WaitAsync(0, ct))
    {
      _logger.LogWarning("Jobspin scrape already running, skipping");
      return new ScrapeResult(0, 0, 0);
    }

    try
    {
      var runStartedAt = DateTime.UtcNow;

      var result = await FeedScraper.RunAsync(
          GetFeedPages,
          _mapper.Map,
          _db,
          _logger,
          SourceKey,
          "Jobspin",
          ct);

      await _db.DeactivateUnseenAsync(SourceKey, runStartedAt, null, result.Seen, _logger, ct);

      return result;
    }
    finally
    {
      Gate.Release();
    }
  }

  private async IAsyncEnumerable<JobspinOffer[]> GetFeedPages([EnumeratorCancellation] CancellationToken ct)
  {
    var xml = await _client.GetFeedAsync(ct);

    yield return _reader.ReadJobspinOffers(xml).ToArray();
  }
}
