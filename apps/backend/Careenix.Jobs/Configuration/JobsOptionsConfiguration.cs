using Careenix.Jobs.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;

namespace Careenix.Jobs.Configuration;

public static class JobsOptionsConfiguration
{
  public static IServiceCollection AddJobsOptionsConfiguration(this IServiceCollection services, IConfiguration configuration)
  {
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
      options => !string.IsNullOrWhiteSpace(options.EmbeddingModel),
      "OpenAi:EmbeddingModel is required.")
    .Validate(
      options => !string.IsNullOrWhiteSpace(options.ApiKey),
      "OpenAi:ApiKey is required.")
    .ValidateOnStart();

    return services;
  }
}