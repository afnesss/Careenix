using Careenix.Business.Models;
using Microsoft.AspNetCore.Identity;

namespace Careenix.Business.Interfaces;

public interface IAuthService
{
  Task<IdentityResult> RegisterAsync(string email, string password, string? displayName);
  Task<LoginResult> LoginAsync(string email, string password);
  Task<LoginResult> RefreshAsync(string rawRefreshToken);
  Task LogoutAsync(string rawRefreshToken);

  Task<GoogleLoginResult> LoginWithGoogleAsync(string googleUserId, string email, string? displayName);
  Task<AuthenticatedUser?> GetCurrentUserAsync(string userId);
}
