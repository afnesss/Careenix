using Careenix.Data.Entities;
using Careenix.Data.Extentions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Careenix.Data.Configurations;

public class VacancyBriefConfiguration : IEntityTypeConfiguration<VacancyBrief>
{
    public void Configure(EntityTypeBuilder<VacancyBrief> builder)
    {
        builder
            .HasOne(p => p.Vacancy)
            .WithMany()
            .HasForeignKey(p => p.VacancyId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(p => new { p.VacancyId, p.Language }).IsUnique();
        builder.Property(p => p.Language).HasMaxLength(2);
        builder.Property(p => p.Content).HasJsonbConversion();
    }
}
