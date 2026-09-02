using Microsoft.AspNetCore.Identity;

namespace Careenix.Business.Interfaces;

public interface IAccountVerificationService
{
  Task SendConfirmationEmailAsync(string email);
  Task<IdentityResult> ConfirmEmailAsync(string userId, string code);
  Task ForgotPasswordAsync(string email);
  Task<IdentityResult> ResetPasswordAsync(string userId, string code, string newPassword);
}
