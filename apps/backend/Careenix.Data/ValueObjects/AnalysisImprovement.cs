using Careenix.Data.Enums;

namespace Careenix.Data.ValueObjects;

public class AnalysisImprovement
{
    public ImprovementKind Kind { get; set; }
    public ImprovementImpact Impact { get; set; }
    public string Text { get; set; } = default!;
}
