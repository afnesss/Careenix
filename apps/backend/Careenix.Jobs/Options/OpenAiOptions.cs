namespace Careenix.Jobs.Options;

public class OpenAiOptions
{
    public const string SectionName = "OpenAi";
    public string Model { get; set; } = default!;

    public string EmbeddingModel { get; set; } = default!;

    public string ApiKey { get; set; } = default!;
}
