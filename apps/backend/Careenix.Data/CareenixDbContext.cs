using Careenix.Data.Entities;
using Careenix.Data.Entities.Base;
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
  public DbSet<UserPreferences> UserPreferences { get; set; }
  public DbSet<EnrichmentField> EnrichmentFields { get; set; }
  public DbSet<Cv> Cv { get; set; }
  public DbSet<VacancyBrief> VacancyBriefs { get; set; }
  public DbSet<VacancyAnalysis> VacancyAnalyses { get; set; }

  protected override void OnModelCreating(ModelBuilder builder)
  {
    base.OnModelCreating(builder);
    builder.HasPostgresExtension("vector");

    builder.ApplyConfigurationsFromAssembly(typeof(CareenixDbContext).Assembly);

    foreach (var entityType in builder.Model.GetEntityTypes())
    {
      if (!typeof(EntityBase).IsAssignableFrom(entityType.ClrType) &&
          !typeof(IAuditable).IsAssignableFrom(entityType.ClrType))
      {
        continue;
      }

      builder.Entity(entityType.ClrType)
        .Property(nameof(EntityBase.CreatedAt))
        .HasDefaultValueSql("NOW()");
    }
  }
}

