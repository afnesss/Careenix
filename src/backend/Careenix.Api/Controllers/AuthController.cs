using Careenix.Api.DTO;
using Careenix.Api.DTO.Auth;
using Careenix.Api.ErrorHandling;
using Careenix.Business.Authentication;
using Careenix.Business.Authentication.Tokens;
using Careenix.Data.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Careenix.Api.Controllers;

public class AuthController : ApiControllerBase
{
  private readonly UserManager<AppUser> _userManager;
  private readonly ILogger<AuthController> _logger;
  private readonly SignInManager<AppUser> _signInManager;

  private readonly JwtService _jwtService;

  // private readonly IJwtService _jwtService;
  private readonly JwtOptions _jwtOptions;
  public AuthController(
    UserManager<AppUser> userManager,
    ILogger<AuthController> logger,
    SignInManager<AppUser> signInManager,
    IOptions<JwtOptions> jwtOptions)
  {
    _userManager = userManager;
    _logger = logger;
    _signInManager = signInManager;
    _jwtOptions = jwtOptions.Value;
  }

  [AllowAnonymous]
  [HttpPost("register")]
  public async Task<ActionResult> Register(RegisterRequest request)
  {
    string email = request.Email.Trim();
    string? displayName = string.IsNullOrWhiteSpace(request.DisplayName) ? null : request.DisplayName.Trim();

    AppUser user = new()
    {
      UserName = email,
      Email = email,
      DisplayName = displayName,
    };

    try
    {
      var result = await _userManager.CreateAsync(user, request.Password);
      if (!result.Succeeded)
      {
        return IdentityErrorMapper.Map(result);
      }

      return StatusCode(
        StatusCodes.Status201Created,
        new { message = "User registered. Email confirmation is required." });
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "An unexpected error occurred while registering a user.");
      return Problem(
        statusCode: StatusCodes.Status500InternalServerError,
        title: "An unexpected error occurred.");
    }

  }

  [AllowAnonymous]
  [HttpPost("login")]
  public async Task<ActionResult> Login(LoginRequest request)
  {
    var user = await _userManager.FindByEmailAsync(request.Email.Trim());

    if (user is null)
    {
      return Unauthorized("Invalid credentials.");
    }
    else if (!user.EmailConfirmed)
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

    var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, false);

    // if (result.IsLockedOut)
    // {
    //   return Unauthorized("User account is locked out.");
    // }
    if (result.IsNotAllowed)
    {
      return Unauthorized("User is not allowed to sign in.");
    }
    else if (!result.Succeeded)
    {
      return Unauthorized("Invalid credentials.");
    }

    var token = await _jwtService.GenerateToken(user);
    var lifetime = TimeSpan.FromMinutes(_jwtOptions.AccessTokenMinutes);

    return Ok(new AuthResponse
    {
      AccessToken = token,
      ExpiresIn = (int)lifetime.TotalSeconds,

      User = new AuthUserResponse
      {
        Id = user.Id,
        Email = user.Email ?? string.Empty,
        CreditBalance = user.CreditBalance,
        DisplayName = user.DisplayName,
        EmailConfirmed = user.EmailConfirmed
      }
    });
  }
}
