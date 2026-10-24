using System.Text.Json;
using Careenix.Data.Embeddings;
using Careenix.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Careenix.Data.Configurations;

public class VacancyConfiguration : IEntityTypeConfiguration<Vacancy>
{
    private static readonly JsonSerializerOptions JsonOptions = new();

    public void Configure(EntityTypeBuilder<Vacancy> builder)
    {
        builder.Property(vacancy => vacancy.SourceKey).HasMaxLength(50);
        builder.Property(vacancy => vacancy.ExternalId).HasMaxLength(500);
        builder.Property(vacancy => vacancy.ExternalUrl).HasMaxLength(500);
        builder.Property(vacancy => vacancy.DedupHash).HasMaxLength(64);
        builder.Property(vacancy => vacancy.Title).HasMaxLength(300);
        builder.Property(vacancy => vacancy.Company).HasMaxLength(200);
        builder.Property(vacancy => vacancy.CompanyExternalId).HasMaxLength(200);
        builder.Property(vacancy => vacancy.CompanyWebsiteUrl).HasMaxLength(500);
        builder.Property(vacancy => vacancy.CompanyLogoUrl).HasMaxLength(500);
        builder.Property(vacancy => vacancy.Category).HasMaxLength(100);
        builder.Property(vacancy => vacancy.LocationRaw).HasMaxLength(1000);
        builder.Property(vacancy => vacancy.Currency).HasMaxLength(3);
        builder.Property(vacancy => vacancy.SalaryUnit).HasMaxLength(10);
        builder.Property(vacancy => vacancy.SalaryMin).HasPrecision(12, 2);
        builder.Property(vacancy => vacancy.SalaryMax).HasPrecision(12, 2);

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

        ConfigureJsonbCollection(builder.Property(vacancy => vacancy.DescriptionBlocks));

        builder.Property(vacancy => vacancy.IsActive).HasDefaultValue(true);

        builder.Property(vacancy => vacancy.SearchVector)
            .HasComputedColumnSql(
                """to_tsvector('cs_unaccent', "Title" || ' ' || "DescriptionText" || ' ' || immutable_array_to_string("Category", ' '))""",
                stored: true);

        builder.HasIndex(vacancy => vacancy.SearchVector)
            .HasMethod("GIN");

        builder.Property(x => x.Embedding).HasColumnType($"vector({EmbeddingText.Dimensions})");
    }

    private static void ConfigureJsonbCollection<T>(PropertyBuilder<ICollection<T>> property)
    {
        property
            .HasColumnType("jsonb")
            .HasConversion(
                items => JsonSerializer.Serialize(items, JsonOptions),
                json => JsonSerializer.Deserialize<ICollection<T>>(json, JsonOptions)!,
                new ValueComparer<ICollection<T>>(
                    (left, right) => JsonSerializer.Serialize(left, JsonOptions)
                                  == JsonSerializer.Serialize(right, JsonOptions),
                    items => JsonSerializer.Serialize(items, JsonOptions).GetHashCode(),
                    items => JsonSerializer.Deserialize<ICollection<T>>(
                        JsonSerializer.Serialize(items, JsonOptions), JsonOptions)!));
    }
}
