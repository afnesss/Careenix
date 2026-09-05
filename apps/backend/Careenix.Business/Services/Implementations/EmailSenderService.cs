

using System.Net.Http.Headers;
using System.Net.Http.Json;
using Careenix.Business.Errors;
using Careenix.Business.Exceptions;
using Careenix.Business.Options;
using Microsoft.Extensions.Options;

namespace Careenix.Business.Services;

public sealed class EmailSenderService(HttpClient httpClient, IOptions<BrevoApiOptions> options) : IEmailSenderService
{
    private const string SendEmailUrl = "https://api.brevo.com/v3/smtp/email";
    public async Task SendTemplateAsync(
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
                email = options.Value.SenderEmail,
                name = options.Value.SenderName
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

        request.Headers.Add("api-key", options.Value.ApiKey);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        request.Content = JsonContent.Create(payload);

        try
        {
            using var response = await httpClient.SendAsync(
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
        catch (HttpRequestException ex)
        {
            throw new InternalServerErrorException(ErrorCodes.Email.SendFailed, ex);
        }
    }


}