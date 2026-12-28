using Careenix.Data.Entities;

namespace Careenix.Business.Matching;

public sealed class ScoredVacancy
{
    public required Vacancy Vacancy { get; init; }
    public required string SourceName { get; init; }
    public string? SourceLogoUrl { get; init; }
    public required decimal Score { get; init; }
}
