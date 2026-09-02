using System.Text;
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
  private const string InvalidConfirmationLinkCode = "InvalidConfirmationLink";
  private const string InvalidPasswordResetTokenCode = "InvalidPasswordResetToken";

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

  public async Task SendConfirmationEmailAsync(string email)
  {
    var user = await _userManager.FindByEmailAsync(email.Trim());

    if (user is null || user.EmailConfirmed)
    {
      return;
    }

    await SendConfirmationEmailAsync(user);
  }

  public async Task<IdentityResult> ConfirmEmailAsync(string userId, string code)
  {
    var user = await _userManager.FindByIdAsync(userId);

    if (user is null)
    {
      return InvalidConfirmationLinkResult();
    }

    if (user.EmailConfirmed)
    {
      return IdentityResult.Success;
    }

    string token;

    try
    {
      token = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));
    }
    catch (FormatException)
    {
      return InvalidConfirmationLinkResult();
    }

    return await _userManager.ConfirmEmailAsync(user, token);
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

  public async Task<IdentityResult> ResetPasswordAsync(string userId, string code, string newPassword)
  {
    var user = await _userManager.FindByIdAsync(userId);

    if (user is null)
    {
      return InvalidPasswordResetTokenResult();
    }

    string token;

    try
    {
      token = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));
    }
    catch (FormatException)
    {
      return InvalidPasswordResetTokenResult();
    }

    var result = await _userManager.ResetPasswordAsync(user, token, newPassword);

    if (result.Succeeded)
    {
      await _tokenService.RevokeAllActiveRefreshTokens(user.Id);
    }

    return result;
  }

  private async Task SendConfirmationEmailAsync(AppUser user)
  {
    if (string.IsNullOrWhiteSpace(user.Email))
    {
      return;
    }

    var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
    var confirmationUrl = _tokenService.CreateUrl(token, $"{_clientUrl}{ConfirmEmailPath}", user.Id);

    try
    {
      await _emailSender.SendEmailConfirmationAsync(user.Email, user.DisplayName, confirmationUrl);
    }
    catch (HttpRequestException exception)
    {
      _logger.LogError(
        exception,
        "Failed to send the confirmation email to user {UserId}.",
        user.Id);
    }
  }

  private static IdentityResult InvalidConfirmationLinkResult()
  {
    return IdentityResult.Failed(new IdentityError
    {
      Code = InvalidConfirmationLinkCode,
      Description = "The confirmation link is invalid or expired."
    });
  }

  private static IdentityResult InvalidPasswordResetTokenResult()
  {
    return IdentityResult.Failed(new IdentityError
    {
      Code = InvalidPasswordResetTokenCode,
      Description = "The password reset link is invalid or expired."
    });
  }
}
