using Careenix.Data;
using Careenix.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Careenix.Jobs.Extensions;

public static class VacancyUpdater
{
  public static async Task<bool?> UpsertAsync(this CareenixDbContext db, Vacancy incoming, CancellationToken ct)
  {
    Vacancy? existing = await db.Vacancies.FirstOrDefaultAsync(v => v.ExternalId == incoming.ExternalId && v.SourceKey == incoming.SourceKey, ct);

    if (existing is null)
    {
      if (!incoming.IsActive)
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

    if (incoming.Language.Count > 0)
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

  private static string? KeepExistingWhenBlank(string? incoming, string? existing) => string.IsNullOrWhiteSpace(incoming) ? existing : incoming;
}
