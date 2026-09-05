using Careenix.Business.Models;

namespace Careenix.Api.DTO.Auth;

public sealed class AuthResponse
{
  public string AccessToken { get; init; } = default!;
  public int ExpiresIn { get; init; }
  public AuthenticatedUser User { get; init; } = default!;
}

public sealed class RefreshTokenResponse
{
  public string AccessToken { get; init; } = default!;
  public int ExpiresIn { get; init; }
}

public sealed class RegisterResponse
{
  public bool EmailSent { get; init; }
}