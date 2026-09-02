using System.Security.Cryptography;
using System.Text;
using Careenix.Business.Authentication.Interfaces;
using Careenix.Business.Authentication.Models;
using Careenix.Business.Emails;
using Careenix.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Careenix.Business.Authentication;

public sealed class AuthService : IAuthService
{
  private readonly UserManager<AppUser> _userManager;
  private readonly ITokenService _tokenService;
  private readonly JwtOptions _jwtOptions;
  private readonly string _clientUrl;
  private readonly IEmailService _emailSender;
  private readonly ILogger<AuthService> _logger;
  private readonly GoogleAuthOptions _googleAuthOptions;

  public AuthService(
    UserManager<AppUser> userManager,
    ITokenService tokenService,
    IOptions<JwtOptions> jwtOptions,
    IConfiguration configuration,
    IEmailService emailSender,
    ILogger<AuthService> logger,
    IOptions<GoogleAuthOptions> googleAuthOptions)
  {
    _userManager = userManager;
    _tokenService = tokenService;
    _jwtOptions = jwtOptions.Value;
    _emailSender = emailSender;
    _logger = logger;
    _googleAuthOptions = googleAuthOptions.Value;

    var clientUrl = configuration["ClientUrl"];

    _clientUrl = clientUrl?.TrimEnd('/') ?? throw new InvalidOperationException("clientUrl is not configured.");
  }

  public async Task<IdentityResult> RegisterAsync(string email, string password, string? displayName)
  {
    string userEmail = email.Trim();
    string? displayUserName = string.IsNullOrWhiteSpace(displayName) ? null : displayName.Trim();

    AppUser user = new()
    {
      UserName = userEmail,
      Email = userEmail,
      DisplayName = displayUserName,
    };

    var result = await _userManager.CreateAsync(user, password);

    if (!result.Succeeded)
    {
      return result;
    }

    await SendConfirmationEmail(user);

    return result;
  }


  public async Task<LoginResult> LoginAsync(string email, string password)
  {
    var user = await _userManager.FindByEmailAsync(email.Trim());

    if (user is null)
    {
      return new LoginResult
      {
        Status = LoginStatus.InvalidCredentials
      };
    }

    var passwordValid = await _userManager.CheckPasswordAsync(user, password);

    if (!passwordValid)
    {
      return new LoginResult
      {
        Status = LoginStatus.InvalidCredentials
      };
    }

    if (!user.EmailConfirmed)
    {
      return new LoginResult
      {
        Status = LoginStatus.EmailConfirmationNeeded
      };
    }

    return await CreateLoginResultAsync(user);
  }

  public async Task SendConfirmationEmail(AppUser user)
  {

    if (string.IsNullOrWhiteSpace(user.Email))
    {
      return;
    }

    var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
    var encodedToken = WebEncoders.Base64UrlEncode(
     Encoding.UTF8.GetBytes(token));

    var confirmationUrl = QueryHelpers.AddQueryString(
        $"{_clientUrl}/confirm-email",
        new Dictionary<string, string?>
        {
          ["userId"] = user.Id,
          ["code"] = encodedToken
        });

    try
    {
      await _emailSender.SendEmailConfirmationAsync(user.Email!, user.DisplayName, confirmationUrl);
    }
    catch (HttpRequestException exception)
    {
      _logger.LogError(
        exception,
        "Failed to send the confirmation email to user {UserId}.",
        user.Id);
    }
  }

  public async Task ResendConfirmationEmailAsync(string email)
  {
    var user = await _userManager.FindByEmailAsync(email.Trim());
    if (user is null || user.EmailConfirmed)
    {
      return;
    }

    await SendConfirmationEmail(user);
  }

  public async Task<IdentityResult> ConfirmEmailAsync(string userId, string code)
  {
    var user = await _userManager.FindByIdAsync(userId);

    if (user is null)
    {
      return IdentityResult.Failed(new IdentityError
      {
        Code = "InvalidConfirmationLink",
        Description = "The confirmation link is invalid or expired."
      });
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
      return IdentityResult.Failed(new IdentityError
      {
        Code = "InvalidConfirmationLink",
        Description = "The confirmation link is invalid or expired."
      });
    }

    return await _userManager.ConfirmEmailAsync(user, token);
  }

  public async Task<LoginResult> RefreshAsync(string rawRefreshToken)
  {
    var storedToken = await _tokenService.ValidateRefreshToken(rawRefreshToken);

    if (storedToken is null)
    {
      return new LoginResult { Status = LoginStatus.InvalidCredentials };
    }

    await _tokenService.RevokeRefreshToken(storedToken);

    var user = await _userManager.FindByIdAsync(storedToken.UserId);

    if (user is null)
    {
      return new LoginResult { Status = LoginStatus.InvalidCredentials };
    }

    string newAccessToken = _tokenService.GenerateJWTToken(user);
    string newRefreshToken = await _tokenService.GenerateRefreshToken(user.Id.ToString());

    return new LoginResult
    {
      Status = LoginStatus.Success,
      AccessToken = newAccessToken,
      RefreshToken = newRefreshToken,
      ExpiresIn = (int)TimeSpan.FromMinutes(_jwtOptions.AccessTokenMinutes).TotalSeconds,
      User = new AuthenticatedUser
      {
        Id = user.Id,
        Email = user.Email ?? string.Empty,
        CreditBalance = user.CreditBalance,
        DisplayName = user.DisplayName,
        EmailConfirmed = user.EmailConfirmed
      }
    };
  }

  public async Task LogoutAsync(string rawRefreshToken)
  {
    var storedToken = await _tokenService.ValidateRefreshToken(rawRefreshToken);

    if (storedToken is null)
    {
      return;
    }

    await _tokenService.RevokeRefreshToken(storedToken);
  }

  public async Task ForgotPasswordAsync(string email)
  {
    var user = await _userManager.FindByEmailAsync(email.Trim());

    if (user is null || !user.EmailConfirmed || string.IsNullOrWhiteSpace(user.Email))
    {
      return;
    }

    var token = await _userManager.GeneratePasswordResetTokenAsync(user);
    var encodedToken = WebEncoders.Base64UrlEncode(
      Encoding.UTF8.GetBytes(token));

    var resetPasswordUrl = QueryHelpers.AddQueryString(
      $"{_clientUrl}/reset-password",
      new Dictionary<string, string?>
      {
        ["userId"] = user.Id,
        ["code"] = encodedToken
      });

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

  public async Task<IdentityResult> ResetPasswordAsync(
    string userId,
    string code,
    string newPassword)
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

  private static IdentityResult InvalidPasswordResetTokenResult()
  {
    return IdentityResult.Failed(new IdentityError
    {
      Code = "InvalidPasswordResetToken",
      Description = "The password reset link is invalid or expired."
    });
  }

  public async Task<GoogleLoginResult> LoginWithGoogleAsync(string googleUserId, string email, string? displayName)
  {
    var user = await _userManager.FindByLoginAsync("Google", googleUserId);

    if (user is null)
    {
      user = await _userManager.FindByEmailAsync(email);

      if (user is null)
      {

        user = new AppUser
        {
          Email = email,
          UserName = email,
          DisplayName = displayName,
          EmailConfirmed = true
        };

        var createResult = await _userManager.CreateAsync(user);

        if (!createResult.Succeeded)
        {
          return new GoogleLoginResult
          {
            IdentityResult = createResult
          };
        }
      }

      var loginInfo = new UserLoginInfo("Google", googleUserId, "Google");
      var result = await _userManager.AddLoginAsync(user, loginInfo);

      if (!result.Succeeded)
      {
        return new GoogleLoginResult
        {
          IdentityResult = result
        };
      }


    }
    return new GoogleLoginResult
    {
      IdentityResult = IdentityResult.Success,
      RefreshToken = await _tokenService.GenerateRefreshToken(user.Id)
    };
  }

  public async Task<AuthenticatedUser?> GetCurrentUserAsync(string userId)
  {
    var user = await _userManager.FindByIdAsync(userId);

    if (user is null)
    {
      return null;
    }

    return new AuthenticatedUser
    {
      Id = user.Id,
      Email = user.Email ?? string.Empty,
      CreditBalance = user.CreditBalance,
      DisplayName = user.DisplayName,
      EmailConfirmed = user.EmailConfirmed
    };
  }

  private async Task<LoginResult> CreateLoginResultAsync(AppUser user)
  {
    var token = _tokenService.GenerateJWTToken(user);
    var lifetime = TimeSpan.FromMinutes(_jwtOptions.AccessTokenMinutes);
    var refreshToken = await _tokenService.GenerateRefreshToken(user.Id);

    return new LoginResult
    {
      Status = LoginStatus.Success,
      AccessToken = token,
      RefreshToken = refreshToken,
      ExpiresIn = (int)lifetime.TotalSeconds,
      User = new AuthenticatedUser
      {
        Id = user.Id,
        Email = user.Email ?? string.Empty,
        CreditBalance = user.CreditBalance,
        DisplayName = user.DisplayName,
        EmailConfirmed = user.EmailConfirmed
      }
    };
  }

}
