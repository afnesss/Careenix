namespace Careenix.Business.Authentication.Models;

public sealed class AuthenticatedUser
{
  public required string Id { get; init; }

  public required string Email { get; init; }

  public string? DisplayName { get; init; }

  public int CreditBalance { get; init; }

  public bool EmailConfirmed { get; init; }
}