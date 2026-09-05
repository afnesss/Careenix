namespace Careenix.Business.Services;

public interface IAccountAccessService
{
  Task<bool> RequestEmailConfirmationAsync(string email);
  Task ConfirmEmailAsync(string userId, string code);
  Task ForgotPasswordAsync(string email);
  Task ResetPasswordAsync(string userId, string code, string newPassword);
}
