using Careenix.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Careenix.Data.Configurations;

public class AppUserConfiguration : IEntityTypeConfiguration<AppUser>
{
    public void Configure(EntityTypeBuilder<AppUser> builder)
    {
        builder.Property(user => user.DisplayName).HasMaxLength(50);

        builder.Property(user => user.CreatedAt).HasDefaultValueSql("NOW()");

        builder.Property(user => user.CreditsRenewedAt).HasDefaultValueSql("NOW()");

        builder.Property(user => user.LastActiveAt).HasDefaultValueSql("NOW()");

        builder.HasIndex(user => user.LastActiveAt);

        builder.Property(user => user.CreditBalance).HasDefaultValue(15);
    }
}
