using Careenix.Data.Entities;
using Careenix.Data.Extentions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Careenix.Data.Configurations;

public class CvConfiguration : IEntityTypeConfiguration<Cv>
{
    public void Configure(EntityTypeBuilder<Cv> builder)
    {
        builder
            .HasOne(p => p.User)
            .WithMany()
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(p => p.UserId).IsUnique();
        builder.Property(p => p.Personal).HasJsonbConversion();
        builder.Property(p => p.Content).HasJsonbConversion();
        builder.Property(p => p.TemplateId).HasMaxLength(50);

    }
}