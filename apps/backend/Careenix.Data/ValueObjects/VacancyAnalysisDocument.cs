using Careenix.Data.Enums;

namespace Careenix.Data.ValueObjects;

public class VacancyBriefContent
{
    public string RoleSummary { get; set; } = default!;
    public List<string> Responsibilities { get; set; } = [];
    public List<BriefRequirement> Requirements { get; set; } = [];
    public List<string> Benefits { get; set; } = [];
}

public class BriefRequirement
{
    public string Id { get; set; } = default!;
    public string Text { get; set; } = default!;
    public RequirementImportance Importance { get; set; }
    public int? MinYears { get; set; }
}

public class CvAnalysisResult
{
    public List<RequirementAssessment> Requirements { get; set; } = [];
    public List<string> Strengths { get; set; } = [];
    public List<AnalysisImprovement> Improvements { get; set; } = [];
    public string SummaryTitle { get; set; } = default!;
    public string Summary { get; set; } = default!;
}

public class RequirementAssessment
{
    public string Id { get; set; } = default!;
    public RequirementStatus Status { get; set; }
    public double? CvYears { get; set; }
    public string? Evidence { get; set; }
}

public class AnalysisImprovement
{
    public ImprovementKind Kind { get; set; }
    public ImprovementImpact Impact { get; set; }
    public string Text { get; set; } = default!;
}
