using System.Text.Json;
using Careenix.Data.Entities;
using Careenix.Data.Objects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Careenix.Data.Configurations;

public class VacancyConfiguration : IEntityTypeConfiguration<Vacancy>
{
    private static readonly JsonSerializerOptions JsonOptions = new();

    public void Configure(EntityTypeBuilder<Vacancy> builder)
    {
        builder.HasOne(vacancy => vacancy.Source)
            .WithMany(source => source.Vacancies)
            .HasForeignKey(vacancy => vacancy.SourceKey)
            .HasPrincipalKey(source => source.Key)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(vacancy => new { vacancy.SourceKey, vacancy.ExternalId })
            .IsUnique();

        builder.HasIndex(vacancy => new { vacancy.IsActive, vacancy.PostedAt });

        builder.HasIndex(vacancy => vacancy.DedupHash);

        builder.HasIndex(vacancy => vacancy.CountryCode);

        builder.HasIndex(vacancy => vacancy.Technologies).HasMethod("GIN");

        builder.HasIndex(vacancy => vacancy.Category).HasMethod("GIN");

        builder.Property(vacancy => vacancy.DescriptionBlocks)
            .HasColumnType("jsonb")
            .HasConversion(
                blocks => JsonSerializer.Serialize(blocks, JsonOptions),
                json => JsonSerializer.Deserialize<ICollection<DescriptionBlock>>(json, JsonOptions)!,
                new ValueComparer<ICollection<DescriptionBlock>>(
                    (left, right) => JsonSerializer.Serialize(left, JsonOptions)
                                  == JsonSerializer.Serialize(right, JsonOptions),
                    blocks => JsonSerializer.Serialize(blocks, JsonOptions).GetHashCode(),
                    blocks => JsonSerializer.Deserialize<ICollection<DescriptionBlock>>(
                        JsonSerializer.Serialize(blocks, JsonOptions), JsonOptions)!));

        builder.Property(vacancy => vacancy.CreatedAt).HasDefaultValueSql("NOW()");

        builder.Property(vacancy => vacancy.UpdatedAt).HasDefaultValueSql("NOW()");

        builder.Property(vacancy => vacancy.IsActive).HasDefaultValue(true);

        builder.HasGeneratedTsVectorColumn(vacancy => vacancy.SearchVector, "cs_unaccent",
        vacancy => new { vacancy.Title, vacancy.DescriptionText })
            .HasIndex(vacancy => vacancy.SearchVector)
            .HasMethod("GIN");
    }
}
