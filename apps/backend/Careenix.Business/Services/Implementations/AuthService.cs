using Careenix.Business.Errors;
using Careenix.Business.Exceptions;
using Careenix.Business.Models;
using Careenix.Business.Options;
using Careenix.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace Careenix.Business.Services;

public sealed class AuthService : IAuthService
{
  private readonly UserManager<AppUser> _userManager;
  private readonly ITokenService _tokenService;
  private readonly JwtOptions _jwtOptions;
  private readonly IAccountAccessService _accountAccessService;
  private readonly ICurrentUser _currentUser;
  public AuthService(
    UserManager<AppUser> userManager,
    ITokenService tokenService,
    IOptions<JwtOptions> jwtOptions,
    IAccountAccessService accountAccessService,
    ICurrentUser currentUser)
  {
    _userManager = userManager;
    _tokenService = tokenService;
    _jwtOptions = jwtOptions.Value;
    _accountAccessService = accountAccessService;
    _currentUser = currentUser;
  }

  public async Task<bool> RegisterAsync(string email, string password, string? displayName)
  {
    string userEmail = email.Trim();
    string? displayUserName = string.IsNullOrWhiteSpace(displayName) ? null : displayName.Trim();

    if (await _userManager.FindByEmailAsync(userEmail) is not null)
    {
      throw new ConflictException(ErrorCodes.Auth.EmailAddressTaken);
    }

    AppUser user = new()
    {
      UserName = userEmail,
      Email = userEmail,
      DisplayName = displayUserName,
    };

    var result = await _userManager.CreateAsync(user, password);

    if (!result.Succeeded)
    {
      throw new HandledException(IdentityErrorMapper.ToAppErrorCode(result.Errors.First().Code));
    }

    return await _accountAccessService.RequestEmailConfirmationAsync(userEmail);
  }

  public async Task<LoginResult> LoginAsync(string email, string password)
  {
    var user = await _userManager.FindByEmailAsync(email.Trim());

    if (user is null)
    {
      throw new UnauthorizedException(ErrorCodes.Auth.InvalidCredentials);
    }

    var passwordValid = await _userManager.CheckPasswordAsync(user, password);

    if (!passwordValid)
    {
      throw new UnauthorizedException(ErrorCodes.Auth.InvalidCredentials);
    }

    if (!user.EmailConfirmed)
    {
      throw new ForbiddenException(ErrorCodes.Auth.EmailConfirmationRequired);
    }

    return await CreateLoginResultAsync(user);
  }

  public async Task<LoginResult> RefreshAsync(string rawRefreshToken)
  {
    var storedToken = await _tokenService.ValidateRefreshToken(rawRefreshToken);

    if (storedToken is null)
    {
      throw new UnauthorizedException(ErrorCodes.Auth.InvalidToken);
    }

    await _tokenService.RevokeRefreshToken(storedToken);

    var user = await _userManager.FindByIdAsync(storedToken.UserId);

    if (user is null)
    {
      throw new UnauthorizedException(ErrorCodes.Auth.InvalidToken);
    }

    string newAccessToken = _tokenService.GenerateJWTToken(user);
    string newRefreshToken = await _tokenService.GenerateRefreshToken(user.Id.ToString());

    if (string.IsNullOrWhiteSpace(newAccessToken) || string.IsNullOrWhiteSpace(newRefreshToken))
    {
      throw new InternalServerErrorException(ErrorCodes.Auth.TokenGenerationFailed);
    }

    return new LoginResult
    {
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

  public async Task<AuthenticatedUser?> GetCurrentUserAsync()
  {
    var user = await _userManager.FindByIdAsync(_currentUser.UserId);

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

    if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(refreshToken))
    {
      throw new InternalServerErrorException(ErrorCodes.Auth.TokenGenerationFailed);
    }

    return new LoginResult
    {
      AccessToken = token,
      RefreshToken = refreshToken,
      ExpiresIn = (int)lifetime.TotalSeconds,
      User = MapToAuthenticatedUser(user)
    };
  }

}
