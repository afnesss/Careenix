

namespace Careenix.Business.Services;

public interface IEmailHelperService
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
