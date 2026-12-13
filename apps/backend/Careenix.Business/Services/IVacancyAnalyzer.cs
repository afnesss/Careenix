using Careenix.Data.ValueObjects;

namespace Careenix.Business.Services;

public interface IVacancyAnalyzer
{
    Task<VacancyBriefContent> GenerateBriefAsync(string title, string description, string language, CancellationToken ct);
    Task<CvAnalysisResult> AnalyzeCvAsync(VacancyBriefContent brief, CvContent cv, string language, CancellationToken ct);
}
