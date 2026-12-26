using System.ClientModel;
using Careenix.Data;
using Careenix.Data.Entities;
using Careenix.Jobs.Enrichment.Services;
using Hangfire;
using Microsoft.EntityFrameworkCore;

namespace Careenix.Jobs.Host.Jobs;

public class EnrichRunner(IVacancyEnrichService enrichService, CareenixDbContext db, ILogger<EnrichRunner> logger)
{
    private const int MaxBatches = 70;

    [DisableConcurrentExecution(timeoutInSeconds: 60)]
    [AutomaticRetry(Attempts = 0)]
    public async Task RunAsync(CancellationToken ct)
    {
        using var timeLimit = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeLimit.CancelAfter(TimeSpan.FromMinutes(15));

        int counter = 0;

        while (counter < MaxBatches && !timeLimit.IsCancellationRequested)
        {
            List<Vacancy> vacancies = await db.Vacancies
            .Where(v => v.EnrichedAt == null && v.IsActive)
            .OrderBy(v => v.UpdatedAt ?? v.CreatedAt)
            .Take(10)
            .ToListAsync(ct);

            counter++;

            if (vacancies.Count == 0) break;

            await Parallel.ForEachAsync(vacancies, CancellationToken.None, async (vacancy, _) =>
            {
                try
                {
                    await enrichService.EnrichAsync(vacancy, timeLimit.Token);
                }
                catch (OperationCanceledException ex)
                {
                    logger.LogWarning(ex, "Operation was canceled for {SourceKey}/{ExternalId}", vacancy.SourceKey, vacancy.ExternalId);
                }
                catch (ClientResultException ex) when (ex.Status == 429)
                {
                    logger.LogCritical(ex, "OpenAI rate limit or quota exceeded, stopping enrichment");
                    timeLimit.Cancel();
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Enrichment failed for {SourceKey}/{ExternalId}", vacancy.SourceKey, vacancy.ExternalId);
                }
            });
            await db.SaveChangesAsync(CancellationToken.None);
        }
    }
}