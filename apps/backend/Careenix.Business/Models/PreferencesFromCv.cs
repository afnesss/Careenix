namespace Careenix.Business.Models;

public sealed class PreferencesFromCv
{
    public string[] DesiredRoles { get; init; } = [];
    public string[] CountryCode { get; init; } = [];
    public string[] City { get; init; } = [];
    public string[] Seniority { get; init; } = [];
    public string[] Technologies { get; init; } = [];
    public string[] Language { get; init; } = [];
    public string? Education { get; init; }
}
