namespace Careenix.Business.Interfaces;

public interface IAccountVerificationService
{
  Task<bool> SendConfirmationEmailAsync(string email);
  Task ConfirmEmailAsync(string userId, string code);
  Task ForgotPasswordAsync(string email);
  Task ResetPasswordAsync(string userId, string code, string newPassword);
}
