using Careenix.Data.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Careenix.Data;

public class CareenixDbContext : IdentityDbContext<AppUser>
{
  public CareenixDbContext(DbContextOptions<CareenixDbContext> options) : base(options)
  {
  }

  public DbSet<RefreshToken> RefreshTokens { get; set; }
  public DbSet<VacancySource> VacancySources { get; set; }
  public DbSet<Vacancy> Vacancies { get; set; }
  protected override void OnModelCreating(ModelBuilder builder)
  {
    base.OnModelCreating(builder);

    builder.ApplyConfigurationsFromAssembly(typeof(CareenixDbContext).Assembly);
  }
}

