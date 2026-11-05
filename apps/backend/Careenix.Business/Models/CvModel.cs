using System.ComponentModel.DataAnnotations;
using Careenix.Data.ValueObjects;

namespace Careenix.Business.Models;

public sealed class CvModel
{
    public CvPersonal Personal { get; init; } = default!;
    public CvContent Content { get; init; } = default!;

    [MaxLength(50)]
    public string TemplateId { get; init; } = default!;
}
