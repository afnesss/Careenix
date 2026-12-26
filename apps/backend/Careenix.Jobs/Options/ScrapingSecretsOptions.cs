namespace Careenix.Jobs.Options;

public class ScrapingSecretsOptions
{
  public const string SectionName = "ScrapingSecrets";
  public string StartupJobsGlobalKey { get; set; } = default!;
}
