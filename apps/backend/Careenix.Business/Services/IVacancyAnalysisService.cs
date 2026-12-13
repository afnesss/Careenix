using Careenix.Business.Models;

namespace Careenix.Business.Services;

public interface IVacancyAnalysisService
{
    Task<VacancyAnalysisResponse?> GetAsync(string userId, Guid vacancyId);
    Task<VacancyAnalysisResponse> AnalyzeAsync(string userId, Guid vacancyId, string language, CancellationToken ct);
}
