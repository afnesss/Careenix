using Careenix.Data.Entities;

namespace Careenix.Jobs.Common;

public static class VacancyUpdater
{
  public static void UpdateFrom(this Vacancy existing, Vacancy incoming)
  {
    existing.Title = incoming.Title;
    existing.ExternalUrl = incoming.ExternalUrl;
    existing.DescriptionText = KeepExistingWhenBlank(incoming.DescriptionText, existing.DescriptionText) ?? existing.DescriptionText;

    if (incoming.DescriptionBlocks.Count > 0)
    {
      existing.DescriptionBlocks = incoming.DescriptionBlocks;
    }

    existing.Company = KeepExistingWhenBlank(incoming.Company, existing.Company);
    existing.CompanyLogoUrl = KeepExistingWhenBlank(incoming.CompanyLogoUrl, existing.CompanyLogoUrl);
    existing.CompanyWebsiteUrl = KeepExistingWhenBlank(incoming.CompanyWebsiteUrl, existing.CompanyWebsiteUrl);
    existing.LocationRaw = KeepExistingWhenBlank(incoming.LocationRaw, existing.LocationRaw);
    existing.City = KeepExistingWhenBlank(incoming.City, existing.City);
    existing.CountryCode = KeepExistingWhenBlank(incoming.CountryCode, existing.CountryCode);
    existing.SalaryMin = incoming.SalaryMin ?? existing.SalaryMin;
    existing.SalaryMax = incoming.SalaryMax ?? existing.SalaryMax;
    existing.Currency = KeepExistingWhenBlank(incoming.Currency, existing.Currency);
    existing.SalaryUnit = KeepExistingWhenBlank(incoming.SalaryUnit, existing.SalaryUnit);
    existing.Language = KeepExistingWhenBlank(incoming.Language, existing.Language);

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

    if (incoming.Technologies.Length > 0)
    {
      existing.Technologies = incoming.Technologies;
    }

    existing.PostedAt = incoming.PostedAt;
    existing.DedupHash = incoming.DedupHash;
    existing.IsActive = true;
    existing.UpdatedAt = DateTime.UtcNow;
  }

  private static string? KeepExistingWhenBlank(string? incoming, string? existing) => string.IsNullOrWhiteSpace(incoming) ? existing : incoming;
}
