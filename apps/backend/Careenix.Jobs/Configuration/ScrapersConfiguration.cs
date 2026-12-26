
using Careenix.Jobs.Sources;
using Careenix.Jobs.Sources.CoolJobs;
using Careenix.Jobs.Sources.Himalayas;
using Careenix.Jobs.Sources.Jobspin;
using Careenix.Jobs.Sources.Mpsv;
using Careenix.Jobs.Sources.Startupjobs;
using Careenix.Jobs.Sources.StartupJobsCz;
using Microsoft.Extensions.DependencyInjection;

namespace Careenix.Jobs.Configuration;

public static class ScrapersConfiguration
{
    public static IServiceCollection AddScrapersConfiguration(this IServiceCollection services)
    {
        services.AddScoped<IVacancyScraper, JobspinScraper>();
        services.AddScoped<IVacancyScraper, StartupjobsScraper>();
        services.AddScoped<IVacancyScraper, StartupJobsCzScraper>();
        services.AddScoped<IVacancyScraper, CoolJobsScraper>();
        services.AddScoped<IVacancyScraper, HimalayasScraper>();
        services.AddScoped<IVacancyScraper, MpsvScraper>();

        services.AddScoped<StartupjobsVerifyRunner>();

        return services;
    }
}