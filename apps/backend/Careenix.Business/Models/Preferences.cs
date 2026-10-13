namespace Careenix.Business.Models;

public sealed class Preferences
{
    public string[] CountryCode { get; init; } = [];
    public string[] City { get; init; } = [];
    public string[] Seniority { get; init; } = [];
    public string[] EmploymentType { get; init; } = [];
    public string[] RemoteType { get; init; } = [];
    public string[] Technologies { get; init; } = [];
    public string[] IndustryGroup { get; init; } = [];
    public decimal? SalaryMin { get; init; }
    public string[] ExcludedSources { get; init; } = [];
}
