using Careenix.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Careenix.Data.Configurations
{
    public class VacancySourceConfiguration : IEntityTypeConfiguration<VacancySource>
    {
        public void Configure(EntityTypeBuilder<VacancySource> builder)
        {
            builder.HasIndex(source => source.Key)
                .IsUnique();

            builder.HasData(new VacancySource
            {
                Id = 1,
                Key = "startupjobs",
                Name = "StartupJobs.cz",
                BaseUrl = "https://www.startupjobs.cz",
                Type = SourceType.Bulk,
                IsEnabled = true
            });
        }
    }
}
