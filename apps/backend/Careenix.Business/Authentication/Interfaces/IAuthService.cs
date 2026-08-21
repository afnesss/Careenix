using Careenix.Business.Authentication.Models;
using Careenix.Data.Entities;
using Microsoft.AspNetCore.Identity;

namespace Careenix.Business.Authentication.Interfaces;

public interface IAuthService
{
  Task<IdentityResult> RegisterAsync(string email, string password, string? displayName);
  Task<LoginResult> LoginAsync(string email, string password);
  Task SendConfirmationEmail(AppUser user);
  Task ResendConfirmationEmailAsync(string email);
  Task<IdentityResult> ConfirmEmailAsync(string userId, string code);
  Task<LoginResult> RefreshAsync(string rawRefreshToken);
  Task LogoutAsync(string rawRefreshToken);
  Task ForgotPasswordAsync(string email);
  Task<IdentityResult> ResetPasswordAsync(
      string userId,
      string code,
      string newPassword);


  Task<GoogleLoginResult> LoginWithGoogleAsync(string googleUserId, string email, string? displayName);
  Task<AuthenticatedUser?> GetCurrentUserAsync(string userId);
}
