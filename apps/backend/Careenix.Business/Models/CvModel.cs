using System.ComponentModel.DataAnnotations;
using Careenix.Data.ValueObjects;

namespace Careenix.Business.Models;

public sealed class CvModel
{
    public string? Name { get; init; }

    [Required]
    public CvPersonal? Personal { get; init; }

    [Required]
    public CvContent? Content { get; init; }

    [Required]
    [MaxLength(50)]
    public string? TemplateId { get; init; }
}
