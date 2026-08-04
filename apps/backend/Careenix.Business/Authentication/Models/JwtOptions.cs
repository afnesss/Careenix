using System.ComponentModel.DataAnnotations;

namespace Careenix.Business.Authentication.Models;

public class JwtOptions
{
  public const string SectionName = "Jwt";

  [Required, MinLength(32)]
  public string SecretKey { get; set; } = null!;

  [Required]
  public string Issuer { get; set; } = null!;

  [Required]
  public string Audience { get; set; } = null!;
  public int AccessTokenMinutes { get; set; } = 15;
  public int RefreshTokenDays { get; set; } = 15;
}