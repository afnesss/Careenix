using Careenix.Data.Entities.Base;
using Careenix.Data.ValueObjects;

namespace Careenix.Data.Entities;

public class VacancyAnalysis : EntityBase
{
    public string UserId { get; set; } = default!;
    public virtual AppUser User { get; set; } = default!;

    public Guid VacancyId { get; set; }
    public virtual Vacancy Vacancy { get; set; } = default!;

    public Guid CvId { get; set; }
    public virtual Cv Cv { get; set; } = default!;

    public Guid BriefId { get; set; }
    public virtual VacancyBrief Brief { get; set; } = default!;

    public DateTime? CvUpdatedAt { get; set; }

    public string Language { get; set; } = default!;

    public int CvFitPercent { get; set; }

    public DateTime AnalyzedAt { get; set; }

    public CvAnalysisResult Result { get; set; } = new();
}


// public record VacancyAnalysisResponse(
//     string RoleSummary,
//     string[] Responsibilities,
//     string[] Benefits,
//     ScoredRequirement[] Requirements,
//     string[] Strengths,
//     AnalysisImprovement[] Improvements,
//     string SummaryTitle,
//     string Summary,
//     int CvFitPercent,
//     Guid CvId,
//     string CvName,
//     string Language,
//     DateTime AnalyzedAt,
//     bool IsStale);