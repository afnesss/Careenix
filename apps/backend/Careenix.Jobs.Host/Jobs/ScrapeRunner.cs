using Careenix.Jobs.Sources;

namespace Careenix.Jobs.Host.Jobs;

public class ScrapeRunner
{
    private readonly IEnumerable<IVacancyScraper> _scrapers;

    public ScrapeRunner(IEnumerable<IVacancyScraper> scrapers)
    {
        _scrapers = scrapers;
    }

    public Task RunAsync(string key, CancellationToken ct)
    {
        var scraper = _scrapers.First(s => s.SourceKey == key);
        return scraper.RunAsync(ct);
    }
}