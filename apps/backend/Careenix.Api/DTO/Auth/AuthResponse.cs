namespace Careenix.Api.DTO.Auth;

public sealed class AuthUserResponse
{
  public required string Id { get; init; }
  public required string Email { get; init; }
  public string? DisplayName { get; init; }
  public bool EmailConfirmed { get; init; }
  public int CreditBalance { get; init; }
}

public sealed class AuthResponse
{
  public required string AccessToken { get; init; }
  public int ExpiresIn { get; init; }
  public required AuthUserResponse User { get; init; }
}

public sealed class RefreshTokenResponse
{
  public required string AccessToken { get; init; }
  public int ExpiresIn { get; init; }
}