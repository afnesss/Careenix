using Careenix.Business.Models;

namespace Careenix.Business.Interfaces;

public interface IAuthService
{
  Task<bool> RegisterAsync(string email, string password, string? displayName);
  Task<LoginResult> LoginAsync(string email, string password);
  Task<LoginResult> RefreshAsync(string rawRefreshToken);
  Task LogoutAsync(string rawRefreshToken);
  Task<AuthenticatedUser?> GetCurrentUserAsync(string userId);
}
