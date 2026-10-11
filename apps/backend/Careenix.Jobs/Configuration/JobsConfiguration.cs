
using Careenix.Jobs.Html;
using Careenix.Jobs.Sources.CoolJobs;
using Careenix.Jobs.Sources.Jobspin;
using Careenix.Jobs.Sources.Startupjobs;
using Careenix.Jobs.Sources.StartupJobsCz;
using AngleSharp.Html.Parser;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Careenix.Jobs.Sources.Himalayas;
using Careenix.Jobs.Sources.Mpsv;
using LanguageDetection;

namespace Careenix.Jobs.Configuration;

public static class JobsConfiguration
{
  public static IServiceCollection AddCareenixJobs(this IServiceCollection services, IConfiguration configuration)
  {

    services.AddSingleton<JobspinReader>();
    services.AddSingleton<JobspinMapper>();
    services.AddSingleton<StartupjobsMapper>();
    services.AddSingleton<CoolJobsMapper>();
    services.AddSingleton<HimalayasMapper>();
    services.AddSingleton<StartupJobsCzMapper>();
    services.AddSingleton<MpsvMapper>();

    services.AddSingleton<DescriptionParser>();
    services.AddSingleton<HtmlParser>();// just for testing cooljobs reader
    services.AddSingleton<CoolJobsDescriptionParser>();

    services.AddSingleton<CoolJobsReader>();

    services.AddSingleton(_ =>
    {
      var detector = new LanguageDetector();
      detector.AddAllLanguages();
      return detector;
    });

    services.AddEnrichmentConfiguration();

    services.AddJobsOptionsConfiguration(configuration);

    services.AddScrapersConfiguration();

    services.AddSourceClientsConfiguration();


    return services;

  }
}