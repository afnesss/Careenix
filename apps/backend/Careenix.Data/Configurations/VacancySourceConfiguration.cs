using Careenix.Data.Constants;
using Careenix.Data.Entities;
using Careenix.Data.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Careenix.Data.Configurations;

public class VacancySourceConfiguration : IEntityTypeConfiguration<VacancySource>
{
    public void Configure(EntityTypeBuilder<VacancySource> builder)
    {
        builder.HasAlternateKey(source => source.Key);

        builder.Property(source => source.Key).HasMaxLength(50);
        builder.Property(source => source.Name).HasMaxLength(100);
        builder.Property(source => source.BaseUrl).HasMaxLength(300);
        builder.Property(source => source.LogoUrl).HasMaxLength(300);

        builder.Property(source => source.Type).HasDefaultValue(SourceType.Bulk);

        builder.Property(source => source.IsEnabled).HasDefaultValue(true);

        builder.HasData(new VacancySource
        {
            Id = 1,
            Key = "startupjobscz",
            Name = "StartupJobs.cz",
            BaseUrl = "https://www.startupjobs.cz",
            LogoUrl = "/sources/startupjobscz.png",
            Type = SourceType.Bulk,
            IsEnabled = true
        },
        new()
        {
            Id = 2,
            Key = VacancySources.Jobspin.Key,
            Name = VacancySources.Jobspin.Name,
            BaseUrl = VacancySources.Jobspin.BaseUrl,
            LogoUrl = VacancySources.Jobspin.LogoUrl,
            Type = SourceType.Bulk,
            IsEnabled = true
        },
        new()
        {
            Id = 3,
            Key = VacancySources.StartupJobs.Key,
            Name = VacancySources.StartupJobs.Name,
            BaseUrl = VacancySources.StartupJobs.BaseUrl,
            LogoUrl = VacancySources.StartupJobs.LogoUrl,
            Type = SourceType.Bulk,
            IsEnabled = true
        },
        new()
        {
            Id = 4,
            Key = VacancySources.CoolJobs.Key,
            Name = VacancySources.CoolJobs.Name,
            BaseUrl = VacancySources.CoolJobs.BaseUrl,
            LogoUrl = VacancySources.CoolJobs.LogoUrl,
            Type = SourceType.Bulk,
            IsEnabled = true
        },
        new()
        {
            Id = 5,
            Key = VacancySources.Himalayas.Key,
            Name = VacancySources.Himalayas.Name,
            BaseUrl = VacancySources.Himalayas.BaseUrl,
            LogoUrl = VacancySources.Himalayas.LogoUrl,
            Type = SourceType.Bulk,
            IsEnabled = true
        },
        new()
        {
            Id = 6,
            Key = VacancySources.Mpsv.Key,
            Name = VacancySources.Mpsv.Name,
            BaseUrl = VacancySources.Mpsv.BaseUrl,
            LogoUrl = VacancySources.Mpsv.LogoUrl,
            Type = SourceType.Bulk,
            IsEnabled = true
        });
    }
}
