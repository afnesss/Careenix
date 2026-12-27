using System.ComponentModel.DataAnnotations;

namespace Careenix.Api.DTO.Analysis;

public sealed class AnalyzeVacancyFilter
{
    [Required]
    public Guid CvId { get; set; }

    [Required]
    public string Language { get; set; } = default!;
}
