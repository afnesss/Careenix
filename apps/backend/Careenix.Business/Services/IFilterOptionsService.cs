using Careenix.Business.Models;

namespace Careenix.Business.Services;

public interface IFilterOptionsService
{
    Task<CityOption[]> GetCityOptions(string? lang);
    Task<FilterOptions> GetFilterOptions();
}
