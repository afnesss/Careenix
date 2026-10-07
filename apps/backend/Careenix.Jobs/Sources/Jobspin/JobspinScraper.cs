

using Careenix.Data;
using Careenix.Data.Constants;
using Careenix.Data.Entities;
using Careenix.Jobs.Common;
using Careenix.Jobs.Extensions;

namespace Careenix.Jobs.Sources.Jobspin;

public class JobspinScraper(
    JobspinClient _client,
    JobspinReader _reader,
    JobspinMapper _mapper,
    CareenixDbContext _db
) : IVacancyScraper
{
  private static readonly SemaphoreSlim Gate = new(1, 1); //only one process can run

  public string SourceKey => VacancySources.Jobspin.Key;

  public async Task<ScrapeResult> RunAsync(CancellationToken ct)
  {
    if (!await Gate.WaitAsync(0, ct))
    {
      return new ScrapeResult(0, 0, 0);
    }

    int seen = 0, added = 0, updated = 0;
    var runStartedAt = DateTime.UtcNow;

    try
    {
      var offers = await _client.GetFeedAsync(ct);

      foreach (var offer in _reader.ReadJobspinOffers(offers))
      {
        seen++;

        Vacancy incoming = _mapper.Map(offer);

        bool? wasAdded = await _db.UpsertAsync(incoming, ct);
        if (wasAdded == true) added++;
        else if (wasAdded == false) updated++;

        if (seen % VacancySources.SaveBatchSize == 0)
        {
          await _db.SaveChangesAsync(ct);
        }
      }

      await _db.SaveChangesAsync(ct);

      await _db.DeactivateUnseenAsync(SourceKey, runStartedAt, null, ct);

      await _db.UpdateStatsAsync(SourceKey, seen, error: null, ct);

      return new ScrapeResult(seen, added, updated);
    }
    catch (Exception ex)
    {
      await _db.UpdateStatsAsync(SourceKey, seen, error: ex.Message, ct);
      throw;
    }
    finally
    {
      Gate.Release();
    }
  }
}