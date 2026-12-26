namespace Careenix.Business.Models;

public sealed class LoginResult
{
  public required string AccessToken { get; init; }
  public required string RefreshToken { get; init; }
  public int ExpiresIn { get; init; }
  public required AuthenticatedUser User { get; init; }
}

public sealed class GoogleLoginResult
{
  public required string RefreshToken { get; init; }
}