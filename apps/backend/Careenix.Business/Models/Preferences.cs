using System.ComponentModel.DataAnnotations;

namespace Careenix.Business.Models;

public sealed class Preferences
{
    public string[] DesiredRoles { get; init; } = [];
    public string[] CountryCode { get; init; } = [];
    public string[] City { get; init; } = [];
    public string[] Seniority { get; init; } = [];
    public string[] EmploymentType { get; init; } = [];
    public string[] RemoteType { get; init; } = [];
    public string[] Technologies { get; init; } = [];
    public string[] IndustryGroup { get; init; } = [];
    public string[] Language { get; init; } = [];

    [AllowedValues("none", "basic", "secondary", "secondary-with-exam",
               "higher-vocational", "bachelor", "master", "doctorate", null)]
    public string? Education { get; init; }

    [Range(0, double.MaxValue)]
    public decimal? SalaryMin { get; init; }

    [MaxLength(3)]
    [AllowedValues("CZK", "USD", "EUR", null)]
    public string? Currency { get; init; }

    public string[] ExcludedSources { get; init; } = [];

    public Guid? SourceCvId { get; init; }
}
