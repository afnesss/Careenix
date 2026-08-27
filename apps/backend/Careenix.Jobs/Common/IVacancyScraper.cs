namespace Careenix.Jobs.Common;

public interface IVacancyScraper
{
  string SourceKey { get; }
  Task<ScrapeResult> RunAsync(CancellationToken ct = default);
}