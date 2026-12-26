using System.ClientModel;
using Careenix.Data;
using Careenix.Data.Embeddings;
using Careenix.Data.Entities;
using Hangfire;
using Microsoft.EntityFrameworkCore;
using OpenAI.Embeddings;
using Pgvector;

namespace Careenix.Jobs.Host.Jobs;

public class EmbeddingRunner(EmbeddingClient embeddingClient, CareenixDbContext db, ILogger<EmbeddingRunner> logger)
{
    private static readonly EmbeddingGenerationOptions Options = new() { Dimensions = EmbeddingText.Dimensions };
    private const int MaxBatches = 100;

    [DisableConcurrentExecution(timeoutInSeconds: 60)]
    [AutomaticRetry(Attempts = 0)]
    public async Task RunAsync(CancellationToken ct)
    {
        using var timeLimit = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeLimit.CancelAfter(TimeSpan.FromMinutes(10));

        int counter = 0;

        while (counter < MaxBatches && !timeLimit.IsCancellationRequested)
        {
            List<Vacancy> vacancies = await db.Vacancies
                .Where(v => v.IsActive && v.EnrichedAt != null && v.Embedding == null)
                .OrderBy(v => v.EnrichedAt)
                .Take(300)
                .ToListAsync(ct);

            counter++;

            if (vacancies.Count == 0) break;

            bool failed = false;

            await Parallel.ForEachAsync(vacancies, CancellationToken.None, async (vacancy, _) =>
            {
                try
                {
                    OpenAIEmbedding embedding = await embeddingClient.GenerateEmbeddingAsync(
                        EmbeddingText.ForVacancy(vacancy), Options, timeLimit.Token);

                    vacancy.Embedding = new Vector(embedding.ToFloats());

                }
                catch (OperationCanceledException ex)
                {
                    logger.LogWarning(ex, "Operation was canceled for {SourceKey}/{ExternalId}", vacancy.SourceKey, vacancy.ExternalId);
                }
                catch (ClientResultException ex) when (ex.Status == 429)
                {
                    logger.LogCritical(ex, "OpenAI rate limit or quota exceeded, stopping embedding");
                    timeLimit.Cancel();
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Embedding failed for {SourceKey}/{ExternalId}", vacancy.SourceKey, vacancy.ExternalId);
                    failed = true;
                }
            });

            await db.SaveChangesAsync(CancellationToken.None);

            if (failed) break;
        }
    }

}