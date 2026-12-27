using Careenix.Data.Enums;

namespace Careenix.Data.ValueObjects;

public class BriefRequirement
{
    public string Id { get; set; } = default!;
    public string Text { get; set; } = default!;
    public RequirementImportance Importance { get; set; }
    public int? MinYears { get; set; }
}
