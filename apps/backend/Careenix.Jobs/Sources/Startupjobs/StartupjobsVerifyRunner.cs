using Careenix.Data;
using Careenix.Data.Constants;
using Careenix.Data.Entities;
using Careenix.Jobs.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Careenix.Jobs.Sources.Startupjobs;

public class StartupjobsVerifyRunner(
    CareenixDbContext db,
    StartupjobsClient client,
    StartupjobsMapper mapper,
    ILogger<StartupjobsVerifyRunner> logger
    )
{
    private const int RecheckAfterHours = 20;

    public async Task RunAsync(CancellationToken ct)
    {
        var cutoff = DateTime.UtcNow.AddDays(-StartupjobsScraper.FeedWindowDays);
        var recheckBefore = DateTime.UtcNow.AddHours(-RecheckAfterHours);

        List<Vacancy> candidates = await db.Vacancies
            .Where(v => v.SourceKey == VacancySources.StartupJobs.Key
                && v.IsActive
                && v.PostedAt < cutoff
                && v.CompanyExternalId != null
                && (v.UpdatedAt ?? v.CreatedAt) < recheckBefore)
            .ToListAsync(ct);

        foreach (var group in candidates.GroupBy(v => v.CompanyExternalId!))
        {
            try
            {
                var offers = await client.GetCompanyJobsAsync(group.Key, ct);
                var liveIds = offers.Select(o => o.Id.ToString()).ToHashSet();

                foreach (var offer in offers)
                {
                    var code = offer.Location?.CountryCode;

                    if ((code is not null && !VacancySources.StartupJobs.AllowedCountries.Contains(code))
                        || (code is null && !string.Equals(offer.WorkplaceType, "remote", StringComparison.OrdinalIgnoreCase)))
                        continue;

                    await db.UpsertAsync(mapper.Map(offer), ct);
                }
                foreach (var vacancy in group)
                {
                    if (liveIds.Contains(vacancy.ExternalId))
                        vacancy.UpdatedAt = DateTime.UtcNow;
                    else
                        vacancy.IsActive = false;
                }

                await db.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Verify failed for company {Slug}", group.Key);
            }
        }
    }
}