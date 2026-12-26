
using System.Net.Http.Headers;
using Careenix.Data.Constants;
using Careenix.Jobs.Options;
using Careenix.Jobs.Sources.CoolJobs;
using Careenix.Jobs.Sources.Himalayas;
using Careenix.Jobs.Sources.Jobspin;
using Careenix.Jobs.Sources.Mpsv;
using Careenix.Jobs.Sources.Startupjobs;
using Careenix.Jobs.Sources.StartupJobsCz;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Careenix.Jobs.Configuration;

public static class SourceClientsConfiguration
{
    private const string UserAgent = "Careenix/0.1";

    private static IServiceCollection AddSourceClient<TClient>(
        this IServiceCollection services,
        string baseUrl,
        Action<IServiceProvider, HttpClient>? configClient)
        where TClient : class
    {
        services.AddHttpClient<TClient>((serviceProdiver, client) =>
        {
            client.BaseAddress = new Uri(baseUrl);
            client.DefaultRequestHeaders.UserAgent.ParseAdd(UserAgent);
            configClient?.Invoke(serviceProdiver, client);
        }).AddStandardResilienceHandler();

        return services;
    }
    public static IServiceCollection AddSourceClientsConfiguration(this IServiceCollection services)
    {
        services.AddSourceClient<JobspinClient>(VacancySources.Jobspin.BaseUrl, (_, client) => client.Timeout = TimeSpan.FromSeconds(30));

        services.AddSourceClient<HimalayasClient>(VacancySources.Himalayas.BaseUrl, (_, client) => client.Timeout = TimeSpan.FromSeconds(30));

        services.AddSourceClient<MpsvClient>(VacancySources.Mpsv.BaseUrl, null);

        services.AddSourceClient<MpsvCodelistProvider>(VacancySources.Mpsv.BaseUrl, null);

        services.AddSourceClient<StartupjobsClient>(VacancySources.StartupJobs.BaseUrl, (serviceProvider, client) =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<ScrapingSecretsOptions>>().Value;
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", options.StartupJobsGlobalKey);
        });

        services.AddSourceClient<CoolJobsClient>(VacancySources.CoolJobs.BaseUrl, null);

        services.AddSourceClient<StartupJobsCzClient>(VacancySources.StartupJobsCz.BaseUrl, (_, client) => client.Timeout = TimeSpan.FromSeconds(30));

        return services;
    }
}