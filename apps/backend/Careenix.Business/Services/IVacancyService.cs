using Careenix.Business.Models;

namespace Careenix.Business.Services;

public interface IVacancyService
{
    Task<MatchedVacancy[]> GetBestVacancies(string? userId);

    Task<MatchedVacancy[]> GetLatestVacancies();

    Task<MatchedVacancy?> GetVacancy(Guid id);
}
