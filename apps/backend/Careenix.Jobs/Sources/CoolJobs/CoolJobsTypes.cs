namespace Careenix.Jobs.Sources.CoolJobs;

public record CoolJobsPage(
  string Html,
  string? NextData
);

public record CoolJobsOffer(
  string Id,
  string Title,
  string ExternalUrl,
  string? Slug,
  string? Salary,
  string? Location,
  string? HomeOfficeProcents,
  string? StartDate,
  string? EmploymentType
);