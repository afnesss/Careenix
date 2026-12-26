using System.ComponentModel.DataAnnotations;

namespace Careenix.Business.Options;

public class JwtOptions
{
  public const string SectionName = "Jwt";

  [Required, MinLength(32)]
  public string SecretKey { get; set; } = default!;

  [Required]
  public string Issuer { get; set; } = default!;

  [Required]
  public string Audience { get; set; } = default!;
  public int AccessTokenMinutes { get; set; } = 15;
  public int RefreshTokenDays { get; set; } = 30;
}