namespace Careenix.Api.DTO.Auth;

public sealed class AuthUserResponse
{
  public string Id { get; init; } = default!;
  public string Email { get; init; } = default!;
  public string? DisplayName { get; init; }
  public bool EmailConfirmed { get; init; }
  public int CreditBalance { get; init; }
}

public sealed class AuthResponse
{
  public string AccessToken { get; init; } = default!;
  public int ExpiresIn { get; init; }
  public AuthUserResponse User { get; init; } = default!;
}

public sealed class RefreshTokenResponse
{
  public string AccessToken { get; init; } = default!;
  public int ExpiresIn { get; init; }
}