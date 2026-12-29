using System.ComponentModel.DataAnnotations;

namespace Careenix.Api.DTO.Analysis;

public sealed class AnalysisQuery
{
    [Required]
    public Guid CvId { get; set; }

    [Required]
    public string Language { get; set; } = default!;
}
