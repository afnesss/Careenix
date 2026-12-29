
using System.ComponentModel.DataAnnotations;
using Careenix.Data.ValueObjects;

namespace Careenix.Business.Models;

public sealed class CvSuggestionRequest
{
    public string RoleSummary { get; set; } = default!;
    public List<string> Responsibilities { get; set; } = [];
    public ScoredRequirement[] Requirements { get; set; } = [];

    [Required]
    public CvContent? CvContent { get; set; }

}