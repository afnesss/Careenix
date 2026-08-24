using Careenix.Data.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Careenix.Data;

public class CareenixDbContext : IdentityDbContext<AppUser>
{
  public CareenixDbContext(DbContextOptions<CareenixDbContext> options) : base(options)
  {
  }

  public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

  public DbSet<VacancySource> VacancySources => Set<VacancySource>();
  public DbSet<Vacancy> Vacancies => Set<Vacancy>();
  protected override void OnModelCreating(ModelBuilder builder)
  {
    base.OnModelCreating(builder);

    builder.Entity<RefreshToken>()
    .HasOne(token => token.User) //connection to user, one token to one user
    .WithMany() // user can be with many tokens
    .HasForeignKey(token => token.UserId)
    .OnDelete(DeleteBehavior.Cascade);

    builder.Entity<RefreshToken>()
    .HasIndex(token => token.TokenHash)
    .IsUnique();

    builder.ApplyConfigurationsFromAssembly(typeof(CareenixDbContext).Assembly);
  }
}

