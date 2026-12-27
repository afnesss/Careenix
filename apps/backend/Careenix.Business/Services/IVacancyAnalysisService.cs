using Careenix.Business.Models;

namespace Careenix.Business.Services;

public interface IVacancyAnalysisService
{
    Task<VacancyAnalysisResponse?> GetAsync(Guid vacancyId);
    Task<VacancyAnalysisResponse> AnalyzeAsync(Guid vacancyId, Guid cvId, string language, CancellationToken ct);
}
