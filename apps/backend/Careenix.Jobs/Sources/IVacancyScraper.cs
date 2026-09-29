using Careenix.Jobs.Common;

namespace Careenix.Jobs.Sources;

public interface IVacancyScraper
{
  string SourceKey { get; }
  Task<ScrapeResult> RunAsync(CancellationToken ct = default);
}