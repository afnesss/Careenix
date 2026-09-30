
using Careenix.Data.Constants;
using Careenix.Jobs.Html;
using Careenix.Jobs.Options;
using Careenix.Jobs.Sources.CoolJobs;
using Careenix.Jobs.Sources.Jobspin;
using Careenix.Jobs.Sources.Startupjobs;
using AngleSharp.Html.Parser;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using Careenix.Jobs.Sources.Himalayas;
using Careenix.Jobs.Sources.Mpsv;
using OpenAI.Chat;
using Careenix.Jobs.Sources;
using LanguageDetection;
using Careenix.Jobs.Enrichment.Services;
using Careenix.Jobs.Enrichment.Services.Implementations;

namespace Careenix.Jobs.Configuration;

public static class JobsConfiguration
{
  private const string UserAgent = "Careenix/0.1";
  public static IServiceCollection AddCareenixJobs(this IServiceCollection services, IConfiguration configuration)
  {


    services.AddSingleton<JobspinReader>();
    services.AddSingleton<JobspinMapper>();
    services.AddSingleton<StartupjobsMapper>();
    services.AddSingleton<CoolJobsMapper>();
    services.AddSingleton<HimalayasMapper>();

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

    services.AddScoped<IVacancyScraper, JobspinScraper>();
    services.AddScoped<IVacancyScraper, StartupjobsScraper>();
    services.AddScoped<IVacancyScraper, CoolJobsScraper>();
    services.AddScoped<IVacancyScraper, HimalayasScraper>();
    services.AddScoped<IVacancyScraper, MpsvScraper>();

    services.AddScoped<IVacancyEnrichService, VacancyEnrichService>();

    services.AddHttpClient<JobspinClient>(client =>
    {
      client.BaseAddress = new Uri(VacancySources.Jobspin.BaseUrl);
      client.DefaultRequestHeaders.UserAgent.ParseAdd(UserAgent);
      client.Timeout = TimeSpan.FromSeconds(30);
    }).AddStandardResilienceHandler();

    services.AddHttpClient<HimalayasClient>(client =>
    {
      client.BaseAddress = new Uri(VacancySources.Himalayas.BaseUrl);
      client.DefaultRequestHeaders.UserAgent.ParseAdd(UserAgent);
      client.Timeout = TimeSpan.FromSeconds(30);
    }).AddStandardResilienceHandler();

    services.AddHttpClient<MpsvClient>(client =>
    {
      client.BaseAddress = new Uri(VacancySources.Mpsv.BaseUrl);
      client.DefaultRequestHeaders.UserAgent.ParseAdd(UserAgent);
    }).AddStandardResilienceHandler();

    services.AddHttpClient<MpsvCodelistProvider>(client =>
    {
      client.BaseAddress = new Uri(VacancySources.Mpsv.BaseUrl);
      client.DefaultRequestHeaders.UserAgent.ParseAdd(UserAgent);
    }).AddStandardResilienceHandler();

    services.AddOptions<ScrapingSecretsOptions>()
    .Bind(configuration.GetSection(ScrapingSecretsOptions.SectionName))
    .Validate(
      options => !string.IsNullOrWhiteSpace(options.StartupJobsGlobalKey),
      "ScrapingSecrets:StartupJobsGlobalKey is required.")
    .ValidateOnStart();

    services.AddOptions<OpenAiOptions>()
    .Bind(configuration.GetSection(OpenAiOptions.SectionName))
    .Validate(
      options => !string.IsNullOrWhiteSpace(options.Model),
      "OpenAi:Model is required.")
    .Validate(
      options => !string.IsNullOrWhiteSpace(options.ApiKey),
      "OpenAi:ApiKey is required.")
    .ValidateOnStart();

    services.AddSingleton(serviceProvider =>
    {
      var options = serviceProvider.GetRequiredService<IOptions<OpenAiOptions>>().Value;
      return new ChatClient(options.Model, options.ApiKey);
    });

    services.AddHttpClient<StartupjobsClient>((serviceProvider, client) =>
    {
      var options = serviceProvider.GetRequiredService<IOptions<ScrapingSecretsOptions>>().Value;

      client.BaseAddress = new Uri(VacancySources.StartupJobs.BaseUrl);
      client.DefaultRequestHeaders.UserAgent.ParseAdd(UserAgent);
      client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", options.StartupJobsGlobalKey);
    }).AddStandardResilienceHandler();

    services.AddHttpClient<CoolJobsClient>(client =>
    {
      client.BaseAddress = new Uri(VacancySources.CoolJobs.BaseUrl);
      client.DefaultRequestHeaders.UserAgent.ParseAdd(UserAgent);
    }).AddStandardResilienceHandler();

    return services;

  }
}