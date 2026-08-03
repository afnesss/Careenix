
namespace Careenix.Api.DTO
{
  public sealed class AuthUserResponse
  {
    public required string Id { get; set; }
    public required string Email { get; set; }
    public string? DisplayName { get; set; }
    public bool EmailConfirmed { get; set; } = false;
    public int CreditBalance { get; set; }

  }
  public class AuthResponse
  {
    public required string AccessToken { get; init; }
    public int ExpiresIn { get; init; }
    public AuthUserResponse User { get; init; } = null!;
  }
}
