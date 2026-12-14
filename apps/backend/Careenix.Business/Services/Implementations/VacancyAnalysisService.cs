using Careenix.Business.Models;
using Careenix.Data;

namespace Careenix.Business.Services.Implementations;

public sealed class VacancyAnalysisService(
    CareenixDbContext db,
    IVacancyAnalyzer analyzer) : IVacancyAnalysisService
{
    public Task<VacancyAnalysisResponse?> GetAsync(string userId, Guid vacancyId)
    {
        throw new NotImplementedException();
    }

    public Task<VacancyAnalysisResponse> AnalyzeAsync(string userId, Guid vacancyId, Guid cvId, string language, CancellationToken ct)
    {
        throw new NotImplementedException();
    }
}
