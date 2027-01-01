using Careenix.Data.Enums;
using Careenix.Data.ValueObjects;

namespace Careenix.Business.Models;

public sealed class VacancyAnalysisResponse
{
    //mame z brief
    public string RoleSummary { get; init; } = default!;
    public string[] Responsibilities { get; init; } = [];
    public string[] Benefits { get; init; } = [];
    public ScoredRequirement[] Requirements { get; init; } = [];

    //mame
    public Guid CvId { get; init; }
    public string Language { get; init; } = default!;
    public DateTime AnalyzedAt { get; init; }
    public string? CvName { get; init; }

    //vraci analysis
    public string[] Strengths { get; init; } = [];
    public AnalysisImprovement[] Improvements { get; init; } = [];
    public CvSuggestion[] Suggestions { get; init; } = [];
    public string SummaryTitle { get; init; } = default!;
    public string Summary { get; init; } = default!;

    //pocitame v requirement scores na zaklade toho co vrati ai a years zkusenosti nejake veci
    public int CvFitPercent { get; init; }

    //jeslti rozbor je aktualni
    public bool IsStale { get; init; }
}

public record ScoredRequirement(
    string Id,
    string Text,
    RequirementImportance Importance,
    int? MinYears,
    double? CvYears,
    string? Evidence,
    int Score,
    RequirementStatus Status);
