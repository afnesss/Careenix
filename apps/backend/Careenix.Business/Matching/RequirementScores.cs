using Careenix.Business.Models;

namespace Careenix.Business.Matching;

public static class RequirementScores
{
    public static readonly IReadOnlyDictionary<string, int> StatusScores = new Dictionary<string, int>
    {
        ["met"] = 100,
        ["mostly"] = 75,
        ["partial"] = 50,
        ["weak"] = 25,
        ["missing"] = 0,
    };

    public static int Score(string status, int? minYears, double? cvYears)
    {
        throw new NotImplementedException();
    }

    public static string StatusFromScore(int score)
    {
        throw new NotImplementedException();
    }

    public static int CvFitPercent(IEnumerable<ScoredRequirement> requirements)
    {
        throw new NotImplementedException();
    }
}
