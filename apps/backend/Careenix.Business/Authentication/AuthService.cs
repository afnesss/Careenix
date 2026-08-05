using System.Text;
using Careenix.Business.Authentication.Interfaces;
using Careenix.Business.Authentication.Models;
using Careenix.Business.Emails;
using Careenix.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace Careenix.Business.Authentication;

public sealed class AuthService : IAuthService
{
  private readonly UserManager<AppUser> _userManager;
  private readonly TokenService _tokenService;
  private readonly JwtOptions _jwtOptions;
  private readonly string _clientUrl;

  private readonly IEmailService _emailSender;

  public AuthService(
    UserManager<AppUser> userManager,
    TokenService tokenService,
    IOptions<JwtOptions> jwtOptions,
    IConfiguration configuration,
    IEmailService emailSender)
  {
    _userManager = userManager;
    _tokenService = tokenService;
    _jwtOptions = jwtOptions.Value;
    _emailSender = emailSender;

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

    var token = _tokenService.GenerateJWTToken(user);
    var lifetime = TimeSpan.FromMinutes(_jwtOptions.AccessTokenMinutes);

    return new LoginResult
    {
      Status = LoginStatus.Success,
      AccessToken = token,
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

  public async Task SendConfirmationEmail(AppUser user)
  {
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

    if (string.IsNullOrWhiteSpace(user.Email))
    {
      return;
    }

    await _emailSender.SendEmailConfirmationAsync(user.Email!, user.DisplayName, confirmationUrl);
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
}
