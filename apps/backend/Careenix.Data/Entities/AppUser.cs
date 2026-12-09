using Microsoft.AspNetCore.Identity;

namespace Careenix.Data.Entities;

public class AppUser : IdentityUser
{
    public string? DisplayName { get; set; }
    public int CreditBalance { get; set; }
    public DateTime CreditsRenewedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime LastActiveAt { get; set; }
}
