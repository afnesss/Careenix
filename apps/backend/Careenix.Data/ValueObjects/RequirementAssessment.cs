using Careenix.Data.Enums;

namespace Careenix.Data.ValueObjects;

public class RequirementAssessment
{
    public string Id { get; set; } = default!;
    public RequirementStatus Status { get; set; }
    public double? CvYears { get; set; }
    public string? Evidence { get; set; }
}
