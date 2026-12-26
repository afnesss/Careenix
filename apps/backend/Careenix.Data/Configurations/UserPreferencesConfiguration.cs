using Careenix.Data.Embeddings;
using Careenix.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Careenix.Data.Configurations;

public class UserPreferencesConfiguration : IEntityTypeConfiguration<UserPreferences>
{
    public void Configure(EntityTypeBuilder<UserPreferences> builder)
    {
        builder
            .HasOne(p => p.User)
            .WithMany() // only for ef core, fakticky bude to 1:1 protoze userid is unique
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(p => p.UserId).IsUnique();

        builder
            .HasOne(p => p.SourceCv)
            .WithMany()
            .HasForeignKey(p => p.SourceCvId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Property(vacancy => vacancy.SalaryMin).HasPrecision(12, 2); // 12 numbers all, 2 after ","

        builder.Property(p => p.Currency).HasMaxLength(3);

        builder.Property(p => p.Education).HasMaxLength(50);

        builder.Property(x => x.Embedding).HasColumnType($"vector({EmbeddingText.Dimensions})");
    }
}