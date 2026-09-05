using System.Text;
using Careenix.Business.Errors;
using Careenix.Business.Exceptions;
using Careenix.Business.Interfaces;
using Careenix.Business.Options;
using Careenix.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Careenix.Business.Services;

public sealed class AccountVerificationService : IAccountVerificationService
{
  private const string ConfirmEmailPath = "/confirm-email";
  private const string ResetPasswordPath = "/reset-password";

  private readonly UserManager<AppUser> _userManager;
  private readonly ITokenService _tokenService;
  private readonly IEmailService _emailSender;
  private readonly ILogger<AccountVerificationService> _logger;
  private readonly string _clientUrl;

  public AccountVerificationService(
    UserManager<AppUser> userManager,
    ITokenService tokenService,
    IEmailService emailSender,
    IOptions<ClientOptions> clientOptions,
    ILogger<AccountVerificationService> logger)
  {
    _userManager = userManager;
    _tokenService = tokenService;
    _emailSender = emailSender;
    _logger = logger;

    _clientUrl = clientOptions.Value.Url.TrimEnd('/');
  }

  public async Task<bool> SendConfirmationEmailAsync(string email)
  {
    var user = await _userManager.FindByEmailAsync(email.Trim());

    if (user is null || user.EmailConfirmed)
    {
      return true;
    }

    return await SendConfirmationEmailAsync(user);
  }

  public async Task ConfirmEmailAsync(string userId, string code)
  {
    var user = await _userManager.FindByIdAsync(userId);

    if (user is null)
    {
      throw new HandledException(ErrorCodes.Auth.InvalidConfirmationLink);
    }

    if (user.EmailConfirmed)
    {
      return;
    }

    string token;

    try
    {
      token = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));
    }
    catch (FormatException)
    {
      throw new HandledException(ErrorCodes.Auth.InvalidConfirmationLink);
    }

    var result = await _userManager.ConfirmEmailAsync(user, token);

    if (!result.Succeeded)
    {
      throw new HandledException(ErrorCodes.Auth.InvalidConfirmationLink);
    }
  }

  public async Task ForgotPasswordAsync(string email)
  {
    var user = await _userManager.FindByEmailAsync(email.Trim());

    if (user is null || !user.EmailConfirmed || string.IsNullOrWhiteSpace(user.Email))
    {
      return;
    }

    var token = await _userManager.GeneratePasswordResetTokenAsync(user);
    var resetPasswordUrl = _tokenService.CreateUrl(token, $"{_clientUrl}{ResetPasswordPath}", user.Id);

    try
    {
      await _emailSender.SendPasswordResetAsync(
        user.Email,
        user.DisplayName,
        resetPasswordUrl);
    }
    catch (HttpRequestException exception)
    {
      _logger.LogError(
        exception,
        "Failed to send password reset email for user {UserId}.",
        user.Id);
    }
  }

  public async Task ResetPasswordAsync(string userId, string code, string newPassword)
  {
    var user = await _userManager.FindByIdAsync(userId);

    if (user is null)
    {
      throw new HandledException(ErrorCodes.Auth.InvalidPasswordResetToken);
    }

    string token;

    try
    {
      token = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));
    }
    catch (FormatException)
    {
      throw new HandledException(ErrorCodes.Auth.InvalidPasswordResetToken);
    }

    var result = await _userManager.ResetPasswordAsync(user, token, newPassword);

    if (!result.Succeeded)
    {
      bool invalidToken = result.Errors.Any(error =>
        error.Code is "InvalidToken" or "InvalidPasswordResetToken");

      if (invalidToken)
      {
        throw new HandledException(ErrorCodes.Auth.InvalidPasswordResetToken);
      }

      throw new HandledException(IdentityErrorMapper.ToAppErrorCode(result.Errors.First().Code));
    }

    await _tokenService.RevokeAllActiveRefreshTokens(user.Id);
  }

  private async Task<bool> SendConfirmationEmailAsync(AppUser user)
  {
    if (string.IsNullOrWhiteSpace(user.Email))
    {
      return true;
    }

    var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
    var confirmationUrl = _tokenService.CreateUrl(token, $"{_clientUrl}{ConfirmEmailPath}", user.Id);

    try
    {
      await _emailSender.SendEmailConfirmationAsync(user.Email, user.DisplayName, confirmationUrl);

      return true;
    }
    catch (HttpRequestException exception)
    {
      _logger.LogError(
        exception,
        "Failed to send the confirmation email to user {UserId}.",
        user.Id);

      return false;
    }
  }
}
