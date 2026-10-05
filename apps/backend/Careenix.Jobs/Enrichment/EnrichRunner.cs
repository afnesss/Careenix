using Careenix.Data;
using Careenix.Data.Entities;
using Careenix.Jobs.Enrichment.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Careenix.Jobs.Enrichment;

public class EnrichRunner(IVacancyEnrichService enrichService, CareenixDbContext db, ILogger<EnrichRunner> logger)
{
    public async Task RunAsync(CancellationToken ct)
    {
        while (true)
        {
            List<Vacancy> vacancies = await db.Vacancies
            .Where(v => v.EnrichedAt == null && v.IsActive)
            .OrderBy(v => v.UpdatedAt ?? v.CreatedAt)
            .Take(10)
            .ToListAsync(ct);

            if (vacancies.Count == 0) break;

            await Parallel.ForEachAsync(vacancies, ct, async (vacancy, ct) =>
            {
                try
                {
                    await enrichService.EnrichAsync(vacancy, ct);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Enrichment failed for {SourceKey}/{ExternalId}", vacancy.SourceKey, vacancy.ExternalId);
                }
            });
            await db.SaveChangesAsync(ct);
        }
    }
}