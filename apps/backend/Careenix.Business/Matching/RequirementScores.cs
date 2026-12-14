using Careenix.Business.Models;
using Careenix.Data.Enums;

namespace Careenix.Business.Matching;

public static class RequirementScores
{
    public static int Score(RequirementStatus status, int? minYears, double? cvYears)
    {
        throw new NotImplementedException();
    }

    public static RequirementStatus StatusFromScore(int score)
    {
        throw new NotImplementedException();
    }

    public static int CvFitPercent(IEnumerable<ScoredRequirement> requirements)
    {
        throw new NotImplementedException();
    }
}
