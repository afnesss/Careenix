using Careenix.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Careenix.Data.Configurations
{
    public class VacancySourceConfiguration : IEntityTypeConfiguration<VacancySource>
    {
        public void Configure(EntityTypeBuilder<VacancySource> builder)
        {
            builder.HasAlternateKey(source => source.Key);

            builder.HasData(new VacancySource
            {
                Id = 1,
                Key = "startupjobscz",
                Name = "StartupJobs.cz",
                BaseUrl = "https://www.startupjobs.cz",
                LogoUrl = "/sources/startupjobscz.png",
                Type = SourceType.Bulk,
                IsEnabled = true
            });

            builder.HasData(new VacancySource
            {
                Id = 2,
                Key = "jobspin",
                Name = "Jobspin.cz",
                BaseUrl = "https://www.jobspin.cz",
                LogoUrl = "/sources/jobspin.png",
                Type = SourceType.Bulk,
                IsEnabled = true
            });

            builder.HasData(new VacancySource
            {
                Id = 3,
                Key = "startup-jobs",
                Name = "Startup.Jobs",
                BaseUrl = "https://startup.jobs",
                LogoUrl = "/sources/startup-jobs.svg",
                Type = SourceType.Bulk,
                IsEnabled = true
            });
        }
    }
}
