using System.ComponentModel.DataAnnotations;

namespace Careenix.Business.Options;

public class BrevoApiOptions
{
  public const string SectionName = "BrevoApi";

  [Required]
  public string ApiKey { get; set; } = default!;

  [Required, EmailAddress]
  public string SenderEmail { get; set; } = default!;

  [Required]
  public string SenderName { get; set; } = default!;

  [Range(1, int.MaxValue)]
  public int ConfirmationTemplateId { get; set; }

  [Range(1, int.MaxValue)]
  public int PasswordResetTemplateId { get; set; }
}
