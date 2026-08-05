using Careenix.Api.DTO.Auth;
using Careenix.Api.ErrorHandling;
using Careenix.Business.Authentication.Interfaces;
using Careenix.Business.Authentication.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Careenix.Api.Controllers;

public class AuthController : ApiControllerBase
{
  private readonly IAuthService _authService;
  public AuthController(IAuthService authService)
  {
    _authService = authService;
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

    return Ok(new AuthResponse
    {
      AccessToken = result.AccessToken!,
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
    var result = await _authService.ConfirmEmailAsync(request.UserId, request.Code);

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
}
