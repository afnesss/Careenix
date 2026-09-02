
using Careenix.Data.Entities.Base;

namespace Careenix.Data.Entities;

public class RefreshToken : EntityBase
{
  public string TokenHash { get; set; } = default!;
  public string UserId { get; set; } = default!;
  public virtual AppUser User { get; set; } = default!;
  public DateTime ExpiresAtUtc { get; set; }
  public DateTime? RevokedAtUtc { get; set; }
}
