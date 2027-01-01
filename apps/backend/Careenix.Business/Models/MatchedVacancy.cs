namespace Careenix.Business.Models;

public record MatchedVacancy(
    Guid Id,
    string Title,
    CompanyInfo Company,
    SourceInfo Source,
    LocationInfo Location,
    SalaryInfo? Salary,
    string[] EmploymentType,
    string[] Seniority,
    string[] Technologies,
    string[] Language,
    string OriginalLanguage,
    string? Education,
    string[] IndustryGroup,
    DateTime? PostedAt,
    MatchInfo? Match);

public record CompanyInfo(string? Name, string? LogoUrl);

public record SourceInfo(string Name, string? LogoUrl, string? Url);

public record LocationInfo(string[] City, string[] CountryCode, string[] RemoteType);

public record SalaryInfo(decimal? Min, decimal? Max, string? Currency, string? Unit);

public record MatchInfo(int Percent, MatchedCriterion[] Criteria);

public record MatchedCriterion(string Type, string? Value);
