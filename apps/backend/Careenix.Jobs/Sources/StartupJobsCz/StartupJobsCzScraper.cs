using System.Runtime.CompilerServices;
using Careenix.Data;
using Careenix.Data.Constants;
using Careenix.Jobs.Common;
using Careenix.Jobs.Extensions;
using Microsoft.Extensions.Logging;

namespace Careenix.Jobs.Sources.StartupJobsCz;

public class StartupJobsCzScraper(
    StartupJobsCzClient _client,
    StartupJobsCzMapper _mapper,
    CareenixDbContext _db,
    ILogger<StartupJobsCzScraper> _logger
) : IVacancyScraper
{
    private static readonly SemaphoreSlim Gate = new(1, 1);

    public string SourceKey => VacancySources.StartupJobsCz.Key;

    public async Task<ScrapeResult> RunAsync(CancellationToken ct)
    {
        if (!await Gate.WaitAsync(0, ct))
        {
            _logger.LogWarning("startupjobs.cz scrape already running, skipping");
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
                "startupjobs.cz",
                ct);

            await _db.DeactivateUnseenAsync(SourceKey, runStartedAt, null, result.Seen, _logger, ct);

            return result;
        }
        finally
        {
            Gate.Release();
        }
    }

    private async IAsyncEnumerable<StartupJobsCzOffer[]> GetFeedPages([EnumeratorCancellation] CancellationToken ct)
    {
        yield return await _client.GetFeedAsync(ct);
    }
}
