using System.ComponentModel.DataAnnotations;

namespace Careenix.Business.Options;

public class OpenAiOptions
{
  public const string SectionName = "OpenAI";

  [Required]
  public string EmbeddingModel { get; set; } = default!;

  [Required]
  public string ApiKey { get; set; } = default!;

  [Required]
  public string CvParseModel { get; set; } = default!;
}
