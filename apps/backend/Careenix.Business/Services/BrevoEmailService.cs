using System.Net.Http.Headers;
using System.Net.Http.Json;
using Careenix.Business.Interfaces;
using Careenix.Business.Options;
using Microsoft.Extensions.Options;

namespace Careenix.Business.Services;

public sealed class BrevoEmailService : IEmailService
{
  private const string SendEmailUrl = "https://api.brevo.com/v3/smtp/email";

  private readonly HttpClient _httpClient;
  private readonly BrevoApiOptions _options;

  public BrevoEmailService(
      HttpClient httpClient,
      IOptions<BrevoApiOptions> options)
  {
    _httpClient = httpClient;
    _options = options.Value;
  }

  private async Task SendTemplateAsync(
      int templateId,
      string recipientEmail,
      string? recipientName,
      object parameters,
      CancellationToken cancellationToken)
  {
    var payload = new
    {
      sender = new
      {
        email = _options.SenderEmail,
        name = _options.SenderName
      },
      to = new[]
        {
          new
          {
              email = recipientEmail,
              name = recipientName?.Trim() ?? ""
          }
              },
      templateId,
      @params = parameters
    };

    var request = new HttpRequestMessage(HttpMethod.Post, SendEmailUrl);

    request.Headers.Add("api-key", _options.ApiKey);
    request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    request.Content = JsonContent.Create(payload);

    using var response = await _httpClient.SendAsync(
    request,
    cancellationToken);

    var responseBody = await response.Content.ReadAsStringAsync(
    cancellationToken);

    if (!response.IsSuccessStatusCode)
    {
      throw new HttpRequestException(
          $"Brevo API returned {(int)response.StatusCode} " +
          $"{response.StatusCode}: {responseBody}");
    }
  }
  public async Task SendEmailConfirmationAsync(
      string recipientEmail,
      string? recipientName,
      string confirmationUrl,
      CancellationToken cancellationToken = default)
  {
    await SendTemplateAsync(_options.ConfirmationTemplateId, recipientEmail, recipientName, new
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
    await SendTemplateAsync(_options.PasswordResetTemplateId, recipientEmail, recipientName, new
    {
      displayName = recipientName?.Trim() ?? "",
      resetPasswordUrl
    }, cancellationToken);
  }
}
