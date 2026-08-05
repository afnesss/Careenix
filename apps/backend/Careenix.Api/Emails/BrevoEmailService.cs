using System.Net.Http.Headers;
using Careenix.Business.Emails;

namespace Careenix.Api.Emails;

public sealed class BrevoEmailService : IEmailService
{
  private const string SendEmailUrl = "https://api.brevo.com/v3/smtp/email";

  private readonly HttpClient _httpClient;
  private readonly string _apiKey;
  private readonly string _senderEmail;
  private readonly string _senderName;
  private readonly int _confirmationTemplateId;

  public BrevoEmailService(HttpClient httpClient, IConfiguration config)
  {
    _httpClient = httpClient;

    _apiKey = config["BrevoApi:ApiKey"] ?? throw new InvalidOperationException("BrevoApi:ApiKey is not configured.");
    _senderEmail = config["BrevoApi:SenderEmail"] ?? throw new InvalidOperationException("BrevoApi:SenderEmail is not configured.");
    _senderName = config["BrevoApi:SenderName"] ?? throw new InvalidOperationException("BrevoApi:SenderName is not configured.");
    if (!int.TryParse(config["BrevoApi:ConfirmationTemplateId"], out _confirmationTemplateId))
    {
      throw new InvalidOperationException("BrevoApi:ConfirmationTemplateId is not configured.");
    }

  }

  public async Task SendEmailConfirmationAsync(string recipientEmail,
      string? recipientName,
      string confirmationUrl,
      CancellationToken cancellationToken = default)
  {
    string displayName = recipientName?.Trim() ?? "";
    var payload = new
    {
      sender = new
      {
        email = _senderEmail,
        name = _senderName
      },
      to = new[]
        {
          new
          {
              email = recipientEmail,
              name = recipientName ?? ""
          }
              },
      templateId = _confirmationTemplateId,
      @params = new
      {
        displayName,
        confirmationUrl
      }
    };

    var request = new HttpRequestMessage(HttpMethod.Post, SendEmailUrl);

    request.Headers.Add("api-key", _apiKey);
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
}