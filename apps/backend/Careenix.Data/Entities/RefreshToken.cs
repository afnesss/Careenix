
namespace Careenix.Data.Entities
{
  public class RefreshToken
  {
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string TokenHash { get; set; }
    public required string UserId { get; set; }
    public virtual AppUser User { get; set; } = null!;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime ExpiresAtUtc { get; set; }
    public DateTime? RevokedAtUtc { get; set; }
  }
}
