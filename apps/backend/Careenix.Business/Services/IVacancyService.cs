using Careenix.Business.Models;

namespace Careenix.Business.Services;

public interface IVacancyService
{
    Task<VacancyPage> GetBestVacancies(int page);

    Task<VacancyPage> GetLatestVacancies(int page);

    Task<MatchedVacancy?> GetVacancy(Guid id);
}
