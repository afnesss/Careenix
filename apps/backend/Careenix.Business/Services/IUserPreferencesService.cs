
using Careenix.Business.Models;

namespace Careenix.Business.Services;

public interface IUserPreferencesService
{
    Task<Preferences> GetAsync();
    Task UpsertAsync(Preferences preferences);
    Task<PreferencesFromCv> FillFromCv(Guid cvId);
}