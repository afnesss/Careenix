
namespace Careenix.Jobs.Sources.Startupjobs;

public record StartupjobsResponse(
  StartupjobsOffer[] Data,
  int TotalCount,
  bool HasMore,
  int? NextCursor
);

public record StartupjobsOffer(
    long Id,
    string Title,
    string Url,
    DateTimeOffset PublishedAt,
    string? EmploymentType,
    string? WorkplaceType,
    StartupjobsLocation? Location,
    StartupjobsRole[]? Roles,
    string? Salary,
    StartupjobsCompany? Company,
    string? DescriptionHtml);

public record StartupjobsLocation(
  string? City,
  string? State,
  string? Country,
  string? CountryCode
);

public record StartupjobsRole(
  string Title,
  string Slug
);

public record StartupjobsCompany(
  string Name,
  string Slug,
  string? Url,
  string? WebsiteUrl,
  string? LogoUrl,
  int ActiveJobsCount
);



