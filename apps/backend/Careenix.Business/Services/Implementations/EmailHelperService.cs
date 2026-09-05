using Careenix.Business.Options;
using Microsoft.Extensions.Options;

namespace Careenix.Business.Services;

public sealed class EmailHelperService(IEmailSenderService emailSender, IOptions<BrevoApiOptions> options) : IEmailHelperService
{
  public async Task SendEmailConfirmationAsync(
      string recipientEmail,
      string? recipientName,
      string confirmationUrl,
      CancellationToken cancellationToken = default)
  {
    await emailSender.SendTemplateAsync(options.Value.ConfirmationTemplateId, recipientEmail, recipientName, new
    {
      displayName = recipientName?.Trim() ?? "",
      confirmationUrl
    }, cancellationToken);

  }

  public async Task SendPasswordResetAsync(
      string recipientEmail,
      string? recipientName,
      string resetPasswordUrl,
      CancellationToken cancellationToken = default)
  {
    await emailSender.SendTemplateAsync(options.Value.PasswordResetTemplateId, recipientEmail, recipientName, new
    {
      displayName = recipientName?.Trim() ?? "",
      resetPasswordUrl
    }, cancellationToken);
  }
}
