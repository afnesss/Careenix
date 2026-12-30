using Careenix.Data.Enums;

namespace Careenix.Data.ValueObjects;

public class CvSuggestion
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Section { get; set; } = default!;
    public string? ItemId { get; set; }
    public string Field { get; set; } = default!;
    public string? Before { get; set; }
    public string? After { get; set; }
    public string? Reason { get; set; }
    public string? RequirementId { get; set; }
    public RequirementStatus? NewStatus { get; set; }
}

public class CvSuggestionsResult
{
    public List<CvSuggestion> Suggestions { get; set; } = [];
}
