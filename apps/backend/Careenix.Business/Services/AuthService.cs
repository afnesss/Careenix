using Careenix.Business.Interfaces;
using Careenix.Business.Models;
using Careenix.Business.Options;
using Careenix.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace Careenix.Business.Services;

public sealed class AuthService : IAuthService
{
  private const string GoogleLoginProvider = "Google";

  private readonly UserManager<AppUser> _userManager;
  private readonly ITokenService _tokenService;
  private readonly JwtOptions _jwtOptions;
  private readonly IAccountVerificationService _accountVerificationService;
  public AuthService(
    UserManager<AppUser> userManager,
    ITokenService tokenService,
    IOptions<JwtOptions> jwtOptions,
    IAccountVerificationService accountVerificationService)
  {
    _userManager = userManager;
    _tokenService = tokenService;
    _jwtOptions = jwtOptions.Value;
    _accountVerificationService = accountVerificationService;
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

    await _accountVerificationService.SendConfirmationEmailAsync(userEmail);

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
      User = MapToAuthenticatedUser(user)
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

  private static AuthenticatedUser MapToAuthenticatedUser(AppUser user)
  {
    return new AuthenticatedUser
    {
      Id = user.Id,
      Email = user.Email ?? string.Empty,
      CreditBalance = user.CreditBalance,
      DisplayName = user.DisplayName,
      EmailConfirmed = user.EmailConfirmed
    };
  }

  public async Task<GoogleLoginResult> LoginWithGoogleAsync(string googleUserId, string email, string? displayName)
  {
    var user = await _userManager.FindByLoginAsync(GoogleLoginProvider, googleUserId);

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

      var loginInfo = new UserLoginInfo(GoogleLoginProvider, googleUserId, GoogleLoginProvider);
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

    return MapToAuthenticatedUser(user);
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
      User = MapToAuthenticatedUser(user)
    };
  }

}
