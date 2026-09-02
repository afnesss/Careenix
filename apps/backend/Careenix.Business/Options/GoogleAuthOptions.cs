namespace Careenix.Business.Options;

public class GoogleAuthOptions
{
  public string ClientId { get; set; } = default!;
  public string ClientSecret { get; set; } = default!;
  public string RedirectUri { get; set; } = default!;
}