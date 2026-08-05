

namespace Careenix.Business.Emails;

public interface IEmailService
{
  Task SendEmailConfirmationAsync(
      string recipientEmail,
      string? recipientName,
      string confirmationUrl,
      CancellationToken cancellationToken = default);
}