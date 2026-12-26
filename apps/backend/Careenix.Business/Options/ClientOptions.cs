using System.ComponentModel.DataAnnotations;

namespace Careenix.Business.Options;

public class ClientOptions
{
  public const string SectionName = "Client";

  [Required, Url]
  public string Url { get; set; } = default!;
}
