using Careenix.Data.ValueObjects;

namespace Careenix.Business.Models;

public record VacancyAnalysisResponse(
    string RoleSummary,
    string[] Responsibilities,
    string[] Benefits,
    ScoredRequirement[] Requirements,
    string[] Strengths,
    AnalysisImprovement[] Improvements,
    string SummaryTitle,
    string Summary,
    int CvFitPercent,
    Guid CvId,
    string CvName,
    string Language,
    DateTime AnalyzedAt,
    bool IsStale);

public record ScoredRequirement(
    string Id,
    string Text,
    RequirementImportance Importance,
    int? MinYears,
    double? CvYears,
    string? Evidence,
    RequirementStatus Status);
