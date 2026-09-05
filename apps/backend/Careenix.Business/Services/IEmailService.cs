

namespace Careenix.Business.Interfaces;

public interface IEmailService
{
  Task SendEmailConfirmationAsync(
      string recipientEmail,
      string? recipientName,
      string confirmationUrl,
      CancellationToken cancellationToken = default);

  Task SendPasswordResetAsync(
      string recipientEmail,
      string? recipientName,
      string resetPasswordUrl,
      CancellationToken cancellationToken = default);
}
