using System.Security.Claims;
using Careenix.Api.Constants;
using Careenix.Api.DTO.Auth;
using Careenix.Business.Interfaces;
using Careenix.Business.Models;
using Careenix.Business.Options;
using Careenix.Api.Controllers.Base;
using Careenix.Api.Extentions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Careenix.Api.Controllers;

public class AuthController : ApiControllerBase
{
  private readonly IAuthService _authService;
  private readonly IAccountVerificationService _accountVerificationService;
  private readonly IGoogleAuthService _googleAuthService;
  private readonly JwtOptions _jwtOptions;
  private readonly string _clientUrl;

  public AuthController(
    IAuthService authService,
    IAccountVerificationService accountVerificationService,
    IGoogleAuthService googleAuthService,
    IOptions<JwtOptions> jwtOptions,
    IOptions<ClientOptions> clientOptions)
  {
    _authService = authService;
    _accountVerificationService = accountVerificationService;
    _googleAuthService = googleAuthService;
    _jwtOptions = jwtOptions.Value;
    _clientUrl = clientOptions.Value.Url.TrimEnd('/');
  }

  [AllowAnonymous]
  [HttpPost("register")]
  public async Task<ActionResult<RegisterResponse>> Register(RegisterRequest request)
  {
    var emailSent = await _authService.RegisterAsync(request.Email, request.Password, request.DisplayName);

    return StatusCode(
      StatusCodes.Status201Created,
      new RegisterResponse { EmailSent = emailSent });
  }

  [HttpGet("me")]
  public async Task<ActionResult<AuthenticatedUser>> Me()
  {
    var userId = User.FindFirstValue(JwtRegisteredClaimNames.Sub);

    if (string.IsNullOrWhiteSpace(userId))
    {
      return Unauthorized();
    }

    var user = await _authService.GetCurrentUserAsync(userId);

    if (user is null)
    {
      return NotFound();
    }

    return Ok(user);
  }

  [AllowAnonymous]
  [HttpPost("login")]
  public async Task<ActionResult<AuthResponse>> Login(LoginRequest request)
  {
    var result = await _authService.LoginAsync(request.Email, request.Password);

    Response.AppendRefreshTokenCookie(result.RefreshToken, _jwtOptions.RefreshTokenDays);

    return Ok(new AuthResponse
    {
      AccessToken = result.AccessToken,
      ExpiresIn = result.ExpiresIn,
      User = result.User
    });
  }

  [AllowAnonymous]
  [HttpPost("confirm-email")]
  public async Task<ActionResult> ConfirmEmail(ConfirmEmailRequest request)
  {
    await _accountVerificationService.ConfirmEmailAsync(request.UserId, request.Code);

    return Ok();
  }

  [HttpPost("logout")]
  public async Task<ActionResult> Logout()
  {
    var refreshToken = Request.Cookies[AuthConstants.RefreshToken];

    if (!string.IsNullOrWhiteSpace(refreshToken))
    {
      await _authService.LogoutAsync(refreshToken);
    }

    Response.DeleteRefreshTokenCookie();

    return Ok();
  }

  [AllowAnonymous]
  [HttpPost("refresh")]
  public async Task<ActionResult<RefreshTokenResponse>> RefreshToken()
  {
    var refreshToken = Request.Cookies[AuthConstants.RefreshToken];

    if (string.IsNullOrWhiteSpace(refreshToken))
    {
      return Unauthorized();
    }

    LoginResult result;

    try
    {
      result = await _authService.RefreshAsync(refreshToken);
    }
    catch (Exception)
    {
      Response.DeleteRefreshTokenCookie();
      throw;
    }

    Response.AppendRefreshTokenCookie(result.RefreshToken, _jwtOptions.RefreshTokenDays);

    return Ok(new RefreshTokenResponse
    {
      AccessToken = result.AccessToken,
      ExpiresIn = result.ExpiresIn
    });

  }

  [AllowAnonymous]
  [HttpPost("resend-confirmation")]
  public async Task<ActionResult> ResendConfirmation(ForgotPasswordRequest request)
  {
    await _accountVerificationService.SendConfirmationEmailAsync(request.Email);

    return Accepted();
  }

  [AllowAnonymous]
  [HttpPost("forgot-password")]
  public async Task<ActionResult> ForgotPassword(ForgotPasswordRequest request)
  {
    await _accountVerificationService.ForgotPasswordAsync(request.Email);

    return Accepted();
  }

  [AllowAnonymous]
  [HttpPost("reset-password")]
  public async Task<ActionResult> ResetPassword(ResetPasswordRequest request)
  {
    await _accountVerificationService.ResetPasswordAsync(
      request.UserId,
      request.Code,
      request.NewPassword);

    Response.DeleteRefreshTokenCookie();

    return Ok();
  }

  [AllowAnonymous]
  [HttpGet("google/complete")]
  public async Task<IActionResult> GoogleLoginComplete()
  {
    var externalResult = await HttpContext.AuthenticateAsync(AuthConstants.GoogleExternal);

    if (!externalResult.Succeeded || externalResult.Principal is null)
    {
      return Unauthorized();
    }

    try
    {
      var result = await _googleAuthService.LoginWithGoogleAsync(externalResult.Principal);

      Response.AppendRefreshTokenCookie(result.RefreshToken, _jwtOptions.RefreshTokenDays);

      return Redirect($"{_clientUrl}/dashboard?googleLogin=success");
    }
    finally
    {
      await HttpContext.SignOutAsync(AuthConstants.GoogleExternal);
    }
  }


  [AllowAnonymous]
  [HttpGet("google")]
  public IActionResult GoogleLogin()
  {
    var properties = new AuthenticationProperties
    {
      RedirectUri = Url.Action(nameof(GoogleLoginComplete), "Auth")
    };

    return Challenge(properties, GoogleDefaults.AuthenticationScheme);
  }
}
