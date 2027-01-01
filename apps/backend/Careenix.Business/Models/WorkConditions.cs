namespace Careenix.Business.Models;

public record WorkConditions(
    string[] EmploymentType,
    string[] RemoteType,
    string[] City,
    string[] CountryCode,
    string[] Seniority,
    decimal? SalaryMin,
    decimal? SalaryMax,
    string? Currency,
    string? SalaryUnit);
