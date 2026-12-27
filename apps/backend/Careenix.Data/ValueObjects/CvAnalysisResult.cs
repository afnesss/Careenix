namespace Careenix.Data.ValueObjects;

public class CvAnalysisResult
{
    public List<RequirementAssessment> Requirements { get; set; } = [];
    public List<string> Strengths { get; set; } = [];
    public List<AnalysisImprovement> Improvements { get; set; } = [];
    public string SummaryTitle { get; set; } = default!;
    public string Summary { get; set; } = default!;
}
