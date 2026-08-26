
using Careenix.Jobs.Html;
using Careenix.Jobs.Sources.Jobspin;
using Microsoft.Extensions.DependencyInjection;

namespace Careenix.Jobs.Configuration;

public static class JobsConfiguration
{
  public static IServiceCollection AddCareenixJobs(this IServiceCollection services)
  {

    services.AddSingleton<DescriptionParser>();
    services.AddSingleton<JobspinReader>();
    services.AddSingleton<JobspinMapper>();

    services.AddHttpClient<JobspinClient>(client =>
    {
      client.BaseAddress = new Uri(JobspinConstants.BaseUrl);
      client.DefaultRequestHeaders.UserAgent.ParseAdd("Careenix/0.1");
      client.Timeout = TimeSpan.FromSeconds(30);
    }).AddStandardResilienceHandler();

    return services;

  }
}