

namespace Careenix.Business.Services;

public interface IEmailSenderService
{
    Task SendTemplateAsync(
          int templateId,
          string recipientEmail,
          string? recipientName,
          object parameters,
          CancellationToken cancellationToken);

}
