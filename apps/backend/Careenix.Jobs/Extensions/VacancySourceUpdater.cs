using Careenix.Data;
using Microsoft.EntityFrameworkCore;

namespace Careenix.Jobs.Extensions;

public static class VacancySourceUpdater
{
  public static async Task UpdateStatsAsync(this CareenixDbContext db, string sourceKey, int itemsCount, string? error, CancellationToken ct)
  {
    var source = await db.VacancySources.FirstOrDefaultAsync(s => s.Key == sourceKey, ct);
    if (source is null)
    {
      return;
    }

    source.LastRunAt = DateTime.UtcNow;
    source.LastError = error;

    if (error is null)
    {
      source.LastSuccessAt = DateTime.UtcNow;
      source.LastItemsCount = itemsCount;
    }

    await db.SaveChangesAsync(ct);
  }
}
