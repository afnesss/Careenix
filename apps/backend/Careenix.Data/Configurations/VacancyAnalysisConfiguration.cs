using Careenix.Data.Entities;
using Careenix.Data.Extentions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Careenix.Data.Configurations;

public class VacancyAnalysisConfiguration : IEntityTypeConfiguration<VacancyAnalysis>
{
    public void Configure(EntityTypeBuilder<VacancyAnalysis> builder)
    {
        builder
            .HasOne(p => p.User)
            .WithMany()
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(p => p.Vacancy)
            .WithMany()
            .HasForeignKey(p => p.VacancyId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(p => p.Cv)
            .WithMany()
            .HasForeignKey(p => p.CvId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(p => p.Brief)
            .WithMany()
            .HasForeignKey(p => p.BriefId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(p => new { p.UserId, p.VacancyId }).IsUnique();
        builder.Property(p => p.Language).HasMaxLength(2);
        builder.Property(p => p.Result).HasJsonbConversion();
        builder.Property(p => p.Suggestions).HasJsonbConversion();
    }
}
