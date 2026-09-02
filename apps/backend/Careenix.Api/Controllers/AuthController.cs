using System.Security.Claims;
using Careenix.Api.Constants;
using Careenix.Api.DTO.Auth;
using Careenix.Api.ErrorHandling;
using Careenix.Business.Interfaces;
using Careenix.Business.Models;
using Careenix.Business.Options;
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
  private readonly JwtOptions _jwtOptions;
  private readonly string _clientUrl;

  public AuthController(
    IAuthService authService,
    IAccountVerificationService accountVerificationService,
    IOptions<JwtOptions> jwtOptions,
    IOptions<ClientOptions> clientOptions)
  {
    _authService = authService;
    _accountVerificationService = accountVerificationService;
    _jwtOptions = jwtOptions.Value;
    _clientUrl = clientOptions.Value.Url.TrimEnd('/');
  }

  [AllowAnonymous]
  [HttpPost("register")]
  public async Task<ActionResult> Register(RegisterRequest request)
  {
    var result = await _authService.RegisterAsync(request.Email, request.Password, request.DisplayName);

    if (!result.Succeeded)
    {
      return IdentityErrorMapper.Map(result);
    }

    return StatusCode(
      StatusCodes.Status201Created,
      new { message = "User registered. Email confirmation is required." });

  }

  [HttpGet("me")]
  public async Task<ActionResult<AuthUserResponse>> Me()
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

    return Ok(new AuthUserResponse
    {
      Id = user.Id,
      Email = user.Email,
      CreditBalance = user.CreditBalance,
      DisplayName = user.DisplayName,
      EmailConfirmed = user.EmailConfirmed
    });
  }

  [AllowAnonymous]
  [HttpPost("login")]
  public async Task<ActionResult<AuthResponse>> Login(LoginRequest request)
  {
    var result = await _authService.LoginAsync(request.Email, request.Password);

    if (result.Status == LoginStatus.InvalidCredentials)
    {
      return Unauthorized(new ProblemDetails
      {
        Status = StatusCodes.Status401Unauthorized,
        Title = "Invalid email or password."
      });
    }

    if (result.Status == LoginStatus.EmailConfirmationNeeded)
    {
      return Problem(
        statusCode: StatusCodes.Status403Forbidden,
        title: "Email confirmation required.",
        detail: "Confirm your email before signing in.",
        extensions: new Dictionary<string, object?>
        {
          ["code"] = "email_confirmation_required"
        });
    }

    if (string.IsNullOrWhiteSpace(result.AccessToken) ||
        string.IsNullOrWhiteSpace(result.RefreshToken))
    {
      return Problem(
        statusCode: StatusCodes.Status500InternalServerError,
        title: "Token generation failed.",
        detail: "Authentication tokens could not be generated.",
        extensions: new Dictionary<string, object?>
        {
          ["code"] = "token_generation_failed"
        });
    }

    Response.Cookies.Append(AuthConstants.RefreshToken, result.RefreshToken,
    new CookieOptions
    {
      HttpOnly = true,
      Secure = true,
      SameSite = SameSiteMode.Strict,
      Expires = DateTimeOffset.UtcNow.AddDays(_jwtOptions.RefreshTokenDays),
      Path = "/"
    });

    return Ok(new AuthResponse
    {
      AccessToken = result.AccessToken,
      ExpiresIn = result.ExpiresIn,

      User = new AuthUserResponse
      {
        Id = result.User!.Id,
        Email = result.User.Email,
        CreditBalance = result.User.CreditBalance,
        DisplayName = result.User.DisplayName,
        EmailConfirmed = result.User.EmailConfirmed
      }
    });
  }

  [AllowAnonymous]
  [HttpPost("confirm-email")]
  public async Task<ActionResult> ConfirmEmail(ConfirmEmailRequest request)
  {
    var result = await _accountVerificationService.ConfirmEmailAsync(request.UserId, request.Code);

    if (!result.Succeeded)
    {
      return Problem(
          statusCode: StatusCodes.Status400BadRequest,
          title: "Invalid confirmation link.",
          detail: "The confirmation link is invalid or expired.",
          extensions: new Dictionary<string, object?>
          {
            ["code"] = "invalid_or_expired_confirmation_link"
          });
    }

    return Ok(new
    {
      message = "Email confirmed successfully."
    });
  }

  [HttpPost("logout")]
  public async Task<ActionResult> Logout()
  {
    var refreshToken = Request.Cookies[AuthConstants.RefreshToken];

    if (!string.IsNullOrWhiteSpace(refreshToken))
    {
      await _authService.LogoutAsync(refreshToken);
    }

    Response.Cookies.Delete(AuthConstants.RefreshToken);

    return Ok(new
    {
      message = "Logged out successfully."
    });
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

    var result = await _authService.RefreshAsync(refreshToken);

    if (result.Status != LoginStatus.Success ||
        string.IsNullOrWhiteSpace(result.AccessToken) ||
        string.IsNullOrWhiteSpace(result.RefreshToken))
    {
      Response.Cookies.Delete(AuthConstants.RefreshToken);
      return Problem(
          statusCode: StatusCodes.Status401Unauthorized,
          title: "Invalid token.",
          detail: "The token is invalid or expired.",
          extensions: new Dictionary<string, object?>
          {
            ["code"] = "invalid_or_expired_token"
          });
    }

    Response.Cookies.Append(AuthConstants.RefreshToken, result.RefreshToken,
    new CookieOptions
    {
      HttpOnly = true,
      Secure = true,
      SameSite = SameSiteMode.Strict,
      Expires = DateTimeOffset.UtcNow.AddDays(_jwtOptions.RefreshTokenDays),
      Path = "/"
    });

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

    return Accepted(new
    {
      message = "If the account exists and is not confirmed yet, a confirmation link has been sent."
    });
  }

  [AllowAnonymous]
  [HttpPost("forgot-password")]
  public async Task<ActionResult> ForgotPassword(ForgotPasswordRequest request)
  {
    await _accountVerificationService.ForgotPasswordAsync(request.Email);

    return Accepted(new
    {
      message = "If an account with this email exists, a password reset link has been sent."
    });
  }

  [AllowAnonymous]
  [HttpPost("reset-password")]
  public async Task<ActionResult> ResetPassword(ResetPasswordRequest request)
  {
    var result = await _accountVerificationService.ResetPasswordAsync(
      request.UserId,
      request.Code,
      request.NewPassword);

    if (!result.Succeeded)
    {
      bool invalidToken = result.Errors.Any(error =>
        error.Code is "InvalidToken" or "InvalidPasswordResetToken");

      if (invalidToken)
      {
        return Problem(
          statusCode: StatusCodes.Status400BadRequest,
          title: "Invalid password reset link.",
          detail: "The password reset link is invalid or expired.",
          extensions: new Dictionary<string, object?>
          {
            ["code"] = "invalid_or_expired_password_reset_token"
          });
      }

      return IdentityErrorMapper.Map(result);
    }

    Response.Cookies.Delete(AuthConstants.RefreshToken);

    return Ok(new
    {
      message = "Password has been reset successfully."
    });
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

    var principal = externalResult.Principal;

    var googleUserId = principal.FindFirstValue(ClaimTypes.NameIdentifier);
    var email = principal.FindFirstValue(ClaimTypes.Email);
    var displayName = principal.FindFirstValue(ClaimTypes.Name);

    if (string.IsNullOrWhiteSpace(googleUserId) ||
        string.IsNullOrWhiteSpace(email))
    {
      await HttpContext.SignOutAsync(AuthConstants.GoogleExternal);

      return Unauthorized();
    }

    var result = await _authService.LoginWithGoogleAsync(googleUserId, email, displayName);
    if (!result.IdentityResult.Succeeded)
    {
      await HttpContext.SignOutAsync(AuthConstants.GoogleExternal);

      return IdentityErrorMapper.Map(
          result.IdentityResult);
    }

    var refreshToken = result.RefreshToken;

    if (refreshToken is null)
    {
      await HttpContext.SignOutAsync(AuthConstants.GoogleExternal);

      return Problem(
          statusCode: StatusCodes.Status500InternalServerError,
          title: "Google login failed.");
    }

    Response.Cookies.Append(AuthConstants.RefreshToken, refreshToken,
      new CookieOptions
      {
        HttpOnly = true,
        Secure = true,
        SameSite = SameSiteMode.Strict,
        Expires = DateTimeOffset.UtcNow.AddDays(_jwtOptions.RefreshTokenDays),
        Path = "/"
      });

    await HttpContext.SignOutAsync(AuthConstants.GoogleExternal);

    return Redirect($"{_clientUrl}/dashboard?googleLogin=success");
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
