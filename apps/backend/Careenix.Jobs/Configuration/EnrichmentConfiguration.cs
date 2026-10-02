using Careenix.Jobs.Options;
using Microsoft.Extensions.DependencyInjection;
using Careenix.Jobs.Enrichment.Services;
using Careenix.Jobs.Enrichment;
using Careenix.Jobs.Enrichment.FieldModules;
using Careenix.Jobs.Enrichment.Services.Implementations;
using Microsoft.Extensions.Options;
using OpenAI.Chat;

namespace Careenix.Jobs.Configuration;

public static class EnrichmentConfiguration
{
    public static IServiceCollection AddEnrichmentConfiguration(this IServiceCollection services)
    {
        services.AddScoped<IVacancyEnrichService, VacancyEnrichService>();

        services.AddScoped<IEnrichmentFieldModule, EducationFieldModule>();
        services.AddScoped<IEnrichmentFieldModule, SalaryFieldModule>();
        services.AddScoped<IEnrichmentFieldModule, LocationFieldModule>();
        services.AddScoped<IEnrichmentFieldModule, SeniorityFieldModule>();
        services.AddScoped<IEnrichmentFieldModule, RemoteTypeFieldModule>();
        services.AddScoped<IEnrichmentFieldModule, EmploymentTypeFieldModule>();
        services.AddScoped<IEnrichmentFieldModule, LanguageFieldModule>();
        services.AddScoped<IEnrichmentFieldModule, IndustryFieldModule>();
        services.AddScoped<IEnrichmentFieldModule, TechnologiesFieldModule>();

        services.AddSingleton(serviceProvider =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<OpenAiOptions>>().Value;
            return new ChatClient(options.Model, options.ApiKey);
        });


        return services;
    }
}