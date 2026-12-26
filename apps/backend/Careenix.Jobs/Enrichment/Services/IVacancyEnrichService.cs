using Careenix.Data.Entities;

namespace Careenix.Jobs.Enrichment.Services;

public interface IVacancyEnrichService
{
    Task EnrichAsync(Vacancy vacancy, CancellationToken ct = default);
}