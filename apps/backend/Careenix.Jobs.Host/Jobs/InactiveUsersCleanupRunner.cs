using Careenix.Data;
using Hangfire;
using Microsoft.EntityFrameworkCore;

namespace Careenix.Jobs.Host.Jobs;

public class InactiveUsersCleanupRunner(CareenixDbContext db, ILogger<InactiveUsersCleanupRunner> logger)
{
    private static readonly TimeSpan InactivityLimit = TimeSpan.FromDays(365);

    [DisableConcurrentExecution(timeoutInSeconds: 60)]
    [AutomaticRetry(Attempts = 0)]
    public async Task RunAsync(CancellationToken ct)
    {
        DateTime cutoff = DateTime.UtcNow - InactivityLimit;

        int deleted = await db.Users
            .Where(user => user.LastActiveAt < cutoff)
            .ExecuteDeleteAsync(ct);//TODO misto smazani jeste posilat email tyden predem

        logger.LogInformation("Deleted {Count} users inactive since {Cutoff:yyyy-MM-dd}", deleted, cutoff);
    }
}
