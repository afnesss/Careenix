using System.Text;
using Careenix.Business.Authentication.Interfaces;
using Careenix.Business.Authentication.Models;
using Careenix.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace Careenix.Business.Authentication;

public sealed class AuthService : IAuthService
{
  private readonly UserManager<AppUser> _userManager;
  private readonly JwtService _jwtService;
  private readonly JwtOptions _jwtOptions;

  private readonly string _clientUrl;

  public AuthService(
    UserManager<AppUser> userManager,
    JwtService jwtService,
    IOptions<JwtOptions> jwtOptions,
    IConfiguration configuration)
  {
    _userManager = userManager;
    _jwtService = jwtService;
    _jwtOptions = jwtOptions.Value;

    var clientUrl = configuration["ClientUrl"];

    _clientUrl = clientUrl.TrimEnd('/');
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

    return await _userManager.CreateAsync(user, password);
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

    var token = _jwtService.GenerateToken(user);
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

  private async Task SendConfirmationEmail(AppUser user)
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
  }
}
