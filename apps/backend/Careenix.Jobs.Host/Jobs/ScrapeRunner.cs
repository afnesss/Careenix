using Careenix.Data.Constants;
using Careenix.Jobs.Sources;
using Careenix.Jobs.Sources.Startupjobs;
using Hangfire;

namespace Careenix.Jobs.Host.Jobs;

public class ScrapeRunner
{
    private readonly IEnumerable<IVacancyScraper> _scrapers;
    private readonly IBackgroundJobClient _jobs;

    public ScrapeRunner(IEnumerable<IVacancyScraper> scrapers, IBackgroundJobClient jobs)
    {
        _scrapers = scrapers;
        _jobs = jobs;
    }

    public async Task RunAsync(string key, CancellationToken ct)
    {
        var scraper = _scrapers.First(s => s.SourceKey == key);
        await scraper.RunAsync(ct);

        if (key == VacancySources.StartupJobs.Key)
        {
            _jobs.Enqueue<StartupjobsVerifyRunner>(r => r.RunAsync(CancellationToken.None));
        }
    }
}