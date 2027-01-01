using Careenix.Business.Models;
using Careenix.Data.Entities;
using Careenix.Data.ValueObjects;

namespace Careenix.Business.Services.Ai;

public interface IVacancyAnalyzer
{
    Task<VacancyBriefContent> GenerateBriefAsync(Vacancy vacancy, string language, CancellationToken ct);
    Task<CvAnalysisResult> AnalyzeCvAsync(
        VacancyBriefContent brief,
        CvContent cv,
        WorkConditions vacancyConditions,
        WorkConditions? preferences,
        string language,
        CancellationToken ct);
}
