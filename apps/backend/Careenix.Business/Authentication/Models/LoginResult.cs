using Microsoft.AspNetCore.Identity;

namespace Careenix.Business.Authentication.Models;

public sealed class LoginResult
{
  public required LoginStatus Status { get; init; }
  public string? AccessToken { get; init; }
  public string? RefreshToken { get; init; }
  public int ExpiresIn { get; init; }
  public AuthenticatedUser? User { get; init; }
}

public sealed class GoogleLoginResult
{
  public IdentityResult IdentityResult { get; init; } = IdentityResult.Success;
  public LoginResult? LoginResult { get; init; }
}