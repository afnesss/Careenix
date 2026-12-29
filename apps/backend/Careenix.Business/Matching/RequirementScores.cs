using Careenix.Business.Models;
using Careenix.Data.Enums;
using Careenix.Data.ValueObjects;

namespace Careenix.Business.Matching;

public static class RequirementScores
{
    public static int Score(RequirementStatus status, int? minYears, double? cvYears)
    {
        int score = (int)status;

        if (minYears is > 0 && cvYears is double years && years < minYears)
        {
            int yearsScore = (int)Math.Round(years / minYears.Value * 100);
            score = Math.Min(score, yearsScore);
        }

        return score;
    }

    public static RequirementStatus StatusFromScore(int score) => score switch
    {
        >= 88 => RequirementStatus.Met,
        >= 63 => RequirementStatus.Mostly,
        >= 38 => RequirementStatus.Partial,
        >= 13 => RequirementStatus.Weak,
        _ => RequirementStatus.Missing,
    };

    public static ScoredRequirement[] ScoreAll(VacancyBriefContent brief, CvAnalysisResult result)
    {
        var assessments = result.Requirements.ToDictionary(a => a.Id);

        return brief.Requirements
            .Select(requirement =>
            {
                var assessment = assessments[requirement.Id];
                int score = Score(assessment.Status, requirement.MinYears, assessment.CvYears);
                return (requirement, assessment, score);
            })
            .OrderByDescending(item => item.score)
            .Select(item => new ScoredRequirement(
                item.requirement.Id,
                item.requirement.Text,
                item.requirement.Importance,
                item.requirement.MinYears,
                item.assessment.CvYears,
                item.assessment.Evidence,
                item.score,
                RequirementScores.StatusFromScore(item.score)))
            .ToArray();
    }

    public static int CvFitPercent(IEnumerable<ScoredRequirement> requirements)
    {
        var weighted = requirements
            .Select(r => (weight: r.Importance == RequirementImportance.Must ? 2 : 1, r.Score))
            .ToList();

        int totalWeight = weighted.Sum(r => r.weight);
        if (totalWeight == 0)
            return 0;

        double earned = weighted.Sum(r => r.weight * r.Score);
        return (int)Math.Round(earned / totalWeight);
    }
}
