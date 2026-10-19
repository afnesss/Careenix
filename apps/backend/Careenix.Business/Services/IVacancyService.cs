using Careenix.Business.Models;

namespace Careenix.Business.Services;

public interface IVacancyService
{
    Task<MatchedVacancy[]> GetBestVacanciesAsync(string? userId);
}
