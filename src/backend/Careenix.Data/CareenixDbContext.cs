using Careenix.Data.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Careenix.Data;

public class CareenixDbContext : IdentityDbContext<AppUser>
{
    public CareenixDbContext(DbContextOptions<CareenixDbContext> options) : base(options)
    {
    }
}
