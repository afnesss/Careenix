

using Careenix.Data;
using Careenix.Data.Constants;
using Careenix.Data.Entities;
using Careenix.Jobs.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Careenix.Jobs.Sources.Startupjobs;

public class StartupjobsScraper(
    StartupjobsClient _client,
    StartupjobsMapper _mapper,
    CareenixDbContext _db,
    ILogger<StartupjobsScraper> _logger
) : IVacancyScraper
{

  private static readonly SemaphoreSlim Gate = new(1, 1);

  public string SourceKey => VacancySources.StartupJobs.Key;

  public async Task<ScrapeResult> RunAsync(CancellationToken ct)
  {
    if (!await Gate.WaitAsync(0, ct))
    {
      _logger.LogWarning("startup.jobs scrape already running, skipping");
      return new ScrapeResult(0, 0, 0);
    }

    try
    {
      string[] codes = ["de", "pl", "at"];

      int seen = 0, added = 0, updated = 0;
      var seenIds = new HashSet<string>();

      foreach (string code in codes)
      {
        var offers = await _client.GetFeedAsync(ct, code);

        foreach (var offer in offers)
        {
          seen++;

          Vacancy incoming = _mapper.Map(offer);

          if (!seenIds.Add(incoming.ExternalId))
          {
            continue;
          }

          Vacancy? existing = await _db.Vacancies.FirstOrDefaultAsync(v => v.ExternalId == incoming.ExternalId && v.SourceKey == incoming.SourceKey, ct);

          if (existing is null)
          {
            _db.Vacancies.Add(incoming);
            added++;
          }
          else
          {
            existing.Title = incoming.Title;
            existing.ExternalUrl = incoming.ExternalUrl;
            existing.DescriptionBlocks = incoming.DescriptionBlocks;
            existing.DescriptionText = incoming.DescriptionText;

            existing.Company = incoming.Company;
            existing.CompanyLogoUrl = incoming.CompanyLogoUrl;
            existing.CompanyWebsiteUrl = incoming.CompanyWebsiteUrl;
            existing.LocationRaw = incoming.LocationRaw;

            existing.City = incoming.City ?? existing.City;
            existing.CountryCode = incoming.CountryCode ?? existing.CountryCode;
            existing.SalaryMin = incoming.SalaryMin ?? existing.SalaryMin;
            existing.SalaryMax = incoming.SalaryMax ?? existing.SalaryMax;
            existing.Currency = incoming.Currency ?? existing.Currency;
            existing.SalaryUnit = incoming.SalaryUnit ?? existing.SalaryUnit;

            if (incoming.Category.Length > 0)
            {
              existing.Category = incoming.Category;
            }
            if (incoming.EmploymentType.Length > 0)
            {
              existing.EmploymentType = incoming.EmploymentType;
            }
            if (incoming.RemoteType.Length > 0)
            {
              existing.RemoteType = incoming.RemoteType;
            }

            existing.PostedAt = incoming.PostedAt;
            existing.DedupHash = incoming.DedupHash;
            existing.IsActive = true;
            existing.UpdatedAt = DateTime.UtcNow;
            updated++;
          }
        }

        await _db.SaveChangesAsync(ct);

        _logger.LogInformation("{Country}: saved. running totals seen={Seen} added={Added} updated={Updated}",
            code, seen, added, updated);


      }
      _logger.LogInformation("startup.jobs finished: seen={Seen} added={Added} updated={Updated} unique={Unique}",
          seen, added, updated, seenIds.Count);

      return new ScrapeResult(seen, added, updated);
    }
    finally
    {
      Gate.Release();
    }
  }

}