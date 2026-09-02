
using Careenix.Data.Constants;
using Careenix.Jobs.Common;
using Careenix.Jobs.Html;
using Careenix.Jobs.Sources.CoolJobs;
using Careenix.Jobs.Sources.Jobspin;
using Careenix.Jobs.Sources.Startupjobs;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Headers;

namespace Careenix.Jobs.Configuration;

public static class JobsConfiguration
{
  public static IServiceCollection AddCareenixJobs(this IServiceCollection services, IConfiguration configuration)
  {

    services.AddSingleton<DescriptionParser>();
    services.AddSingleton<JobspinReader>();
    services.AddSingleton<JobspinMapper>();
    services.AddScoped<IVacancyScraper, JobspinScraper>();
    services.AddSingleton<StartupjobsMapper>();
    services.AddScoped<IVacancyScraper, StartupjobsScraper>();

    services.AddHttpClient<JobspinClient>(client =>
    {
      client.BaseAddress = new Uri(VacancySources.Jobspin.BaseUrl);
      client.DefaultRequestHeaders.UserAgent.ParseAdd("Careenix/0.1");
      client.Timeout = TimeSpan.FromSeconds(30);
    }).AddStandardResilienceHandler();

    var apiKey = configuration["ScrapingSecrets:StartupJobsGlobalKey"] ??
      throw new InvalidOperationException("ScrapingSecrets:StartupJobsGlobalKey is not configured.");

    services.AddHttpClient<StartupjobsClient>(client =>
    {
      client.BaseAddress = new Uri(VacancySources.StartupJobs.BaseUrl);
      client.DefaultRequestHeaders.UserAgent.ParseAdd("Careenix/0.1");
      client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
    }).AddStandardResilienceHandler();

    services.AddHttpClient<CoolJobsClient>(client =>
    {
      client.BaseAddress = new Uri(CoolJobsConstants.BaseUrl);
      client.DefaultRequestHeaders.UserAgent.ParseAdd("Careenix/0.1");
    }).AddStandardResilienceHandler();

    return services;

  }
}