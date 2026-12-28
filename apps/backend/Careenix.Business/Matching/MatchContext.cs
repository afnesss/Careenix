using Careenix.Business.Models;

namespace Careenix.Business.Matching;

public sealed record MatchContext(
    Preferences Preferences,
    MatchWeights Weights,
    bool AcceptsRemote,
    string[] NormalizedCities,
    string[] RoleQueries,
    string[] MatchingSeniority,
    string[] AcceptedEmployment,
    string[] SatisfiedEducation,
    string[] SatisfiedLanguage,
    string[] NearLanguage,
    int TechnologiesCap,
    decimal TechnologiesWeight,
    decimal SalaryMinNormalized,
    decimal RelevanceBase,
    decimal RelevanceDivisor,
    decimal FitBase,
    decimal FitDivisor)
{
    public decimal MaxScore => Weights.Total;
}
