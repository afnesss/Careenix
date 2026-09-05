using System.Security.Claims;
using Careenix.Business.Errors;
using Careenix.Business.Exceptions;
using Careenix.Business.Interfaces;
using Careenix.Business.Models;
using Careenix.Data.Entities;
using Microsoft.AspNetCore.Identity;

namespace Careenix.Business.Services;

public sealed class GoogleAuthService : IGoogleAuthService
{
  private const string GoogleLoginProvider = "Google";

  private readonly UserManager<AppUser> _userManager;
  private readonly ITokenService _tokenService;

  public GoogleAuthService(
    UserManager<AppUser> userManager,
    ITokenService tokenService)
  {
    _userManager = userManager;
    _tokenService = tokenService;
  }

  public async Task<GoogleLoginResult> LoginWithGoogleAsync(ClaimsPrincipal principal)
  {
    var googleUserId = principal.FindFirstValue(ClaimTypes.NameIdentifier);
    var email = principal.FindFirstValue(ClaimTypes.Email);
    var displayName = principal.FindFirstValue(ClaimTypes.Name);

    if (string.IsNullOrWhiteSpace(googleUserId) || string.IsNullOrWhiteSpace(email))
    {
      throw new UnauthorizedException(ErrorCodes.Auth.InvalidCredentials);
    }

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
          throw new HandledException(IdentityErrorMapper.ToAppErrorCode(createResult.Errors.First().Code));
        }
      }

      var loginInfo = new UserLoginInfo(GoogleLoginProvider, googleUserId, GoogleLoginProvider);
      var result = await _userManager.AddLoginAsync(user, loginInfo);

      if (!result.Succeeded)
      {
        throw new HandledException(IdentityErrorMapper.ToAppErrorCode(result.Errors.First().Code));
      }

    }

    var refreshToken = await _tokenService.GenerateRefreshToken(user.Id);

    if (string.IsNullOrWhiteSpace(refreshToken))
    {
      throw new InternalServerErrorException(ErrorCodes.Auth.TokenGenerationFailed);
    }

    return new GoogleLoginResult
    {
      RefreshToken = refreshToken
    };
  }
}
