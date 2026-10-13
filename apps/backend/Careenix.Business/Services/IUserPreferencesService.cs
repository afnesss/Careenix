
using Careenix.Business.Models;

namespace Careenix.Business.Services;

public interface IUserPreferencesService
{
    Task<Preferences> GetAsync(string userId);
    Task UpsertAsync(string userId, Preferences preferences);
}