using Careenix.Data;
using Careenix.Data.Constants;
using Careenix.Data.Entities;
using Careenix.Jobs.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Careenix.Jobs.Extensions;

public static class VacancyUpdater
{
  private const int LocationRawMaxLength = 1000;

  public static async Task<bool?> UpsertAsync(this CareenixDbContext db, Vacancy incoming, CancellationToken ct)
  {
    incoming.LocationRaw = Truncate(incoming.LocationRaw, LocationRawMaxLength);
    incoming.City = CityNames.ToCanonical(incoming.City);

    Vacancy? existing = await db.Vacancies.FirstOrDefaultAsync(v => v.ExternalId == incoming.ExternalId && v.SourceKey == incoming.SourceKey, ct);

    if (existing is null)
    {
      if (!incoming.IsActive || ForeignScriptDetector.IsForeign(incoming.Title + " " + incoming.DescriptionText))
      {
        return null;
      }

      incoming.PostedAt ??= DateTime.UtcNow;
      var isDuplicate = await db.Vacancies.AnyAsync(v => v.DedupHash == incoming.DedupHash, ct);
      if (isDuplicate) return null;
      db.Vacancies.Add(incoming);
      return true;
    }

    existing.UpdateFrom(incoming);
    return false;
  }

  public static void UpdateFrom(this Vacancy existing, Vacancy incoming)
  {
    if (existing.Title != incoming.Title
        || (!string.IsNullOrWhiteSpace(incoming.DescriptionText) && existing.DescriptionText != incoming.DescriptionText)
        || (!string.IsNullOrWhiteSpace(incoming.LocationRaw) && existing.LocationRaw != incoming.LocationRaw))
    {
      existing.Title = incoming.Title;
      existing.DescriptionText = KeepExistingWhenBlank(incoming.DescriptionText, existing.DescriptionText) ?? existing.DescriptionText;
      existing.LocationRaw = KeepExistingWhenBlank(incoming.LocationRaw, existing.LocationRaw);
      existing.EnrichedAt = null;
    }

    existing.ExternalUrl = incoming.ExternalUrl;

    if (incoming.DescriptionBlocks.Count > 0)
    {
      existing.DescriptionBlocks = incoming.DescriptionBlocks;
    }

    existing.Company = KeepExistingWhenBlank(incoming.Company, existing.Company);
    existing.CompanyLogoUrl = KeepExistingWhenBlank(incoming.CompanyLogoUrl, existing.CompanyLogoUrl);
    existing.CompanyWebsiteUrl = KeepExistingWhenBlank(incoming.CompanyWebsiteUrl, existing.CompanyWebsiteUrl);

    if (incoming.City.Length > 0)
    {
      existing.City = incoming.City;
    }

    if (incoming.CountryCode.Length > 0)
    {
      existing.CountryCode = incoming.CountryCode;
    }

    existing.SalaryMin = incoming.SalaryMin ?? existing.SalaryMin;
    existing.SalaryMax = incoming.SalaryMax ?? existing.SalaryMax;
    existing.Currency = KeepExistingWhenBlank(incoming.Currency, existing.Currency);
    existing.SalaryUnit = KeepExistingWhenBlank(incoming.SalaryUnit, existing.SalaryUnit);

    if (incoming.Language.Length > 0)
    {
      existing.Language = incoming.Language;
    }

    existing.Education = KeepExistingWhenBlank(incoming.Education, existing.Education);

    if (incoming.Category.Length > 0)
    {
      existing.Category = incoming.Category;
    }

    if (incoming.Seniority.Length > 0)
    {
      existing.Seniority = incoming.Seniority;
    }

    if (incoming.EmploymentType.Length > 0)
    {
      existing.EmploymentType = incoming.EmploymentType;
    }

    if (incoming.RemoteType.Length > 0)
    {
      existing.RemoteType = incoming.RemoteType;
    }

    existing.PostedAt = incoming.PostedAt ?? existing.PostedAt;
    existing.DedupHash = incoming.DedupHash;
    existing.IsActive = incoming.IsActive;
    existing.UpdatedAt = DateTime.UtcNow;
  }

  private static string? KeepExistingWhenBlank(string? incoming, string? existing) =>
    string.IsNullOrWhiteSpace(incoming) ? existing : incoming;

  private static string? Truncate(string? value, int maxLength) =>
    value is null || value.Length <= maxLength ? value : value[..maxLength];

  public static Task<int> DeactivateUnseenAsync(
      this CareenixDbContext db,
      string sourceKey,
      DateTime runStartedAt,
      DateTime? postedAfter,
      int feedCount,
      ILogger logger,
      CancellationToken ct)
  {
    if (feedCount == 0)
    {
      logger.LogError("{Source}: feed returned 0 offers, skipping deactivation", sourceKey);
      return Task.FromResult(0);
    }

    var query = db.Vacancies.Where(v => v.SourceKey == sourceKey && v.IsActive && (v.UpdatedAt ?? v.CreatedAt) < runStartedAt);

    //for startup-jobs, it has new vacancies for 14 last days, if the vacancy is new (less then 14 days old) and wasnt found - deactivate
    if (postedAfter is { } cutoff)
    {
      query = query.Where(v => v.PostedAt > cutoff);
    }
    return query.ExecuteUpdateAsync(setters => setters.SetProperty(v => v.IsActive, false), ct);
  }

  public static Task<int> DeactivateMissingAsync(
      this CareenixDbContext db,
      string sourceKey,
      IReadOnlyCollection<string> feedExternalIds,
      ILogger logger,
      CancellationToken ct)
  {
    if (feedExternalIds.Count == 0)
    {
      logger.LogError("{Source}: feed returned 0 offers, skipping deactivation", sourceKey);
      return Task.FromResult(0);
    }

    var ids = feedExternalIds.ToArray();

    return db.Vacancies
      .Where(v => v.SourceKey == sourceKey && v.IsActive && !ids.Contains(v.ExternalId))
      .ExecuteUpdateAsync(setters => setters.SetProperty(v => v.IsActive, false), ct);
  }
}
