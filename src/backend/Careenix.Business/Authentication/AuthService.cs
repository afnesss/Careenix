using Careenix.Business.Authentication.Interfaces;
using Careenix.Business.Authentication.Models;
using Careenix.Business.Authentication.Tokens;
using Careenix.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace Careenix.Business.Authentication;

public sealed class AuthService : IAuthService
{
  private readonly UserManager<AppUser> _userManager;
  private readonly JwtService _jwtService;
  private readonly JwtOptions _jwtOptions;

  public AuthService(
    UserManager<AppUser> userManager,
    JwtService jwtService,
    IOptions<JwtOptions> jwtOptions)
  {
    _userManager = userManager;
    _jwtService = jwtService;
    _jwtOptions = jwtOptions.Value;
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
}
