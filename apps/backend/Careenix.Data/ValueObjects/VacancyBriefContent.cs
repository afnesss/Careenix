namespace Careenix.Data.ValueObjects;

public class VacancyBriefContent
{
    public string RoleSummary { get; set; } = default!;
    public List<string> Responsibilities { get; set; } = [];
    public List<BriefRequirement> Requirements { get; set; } = [];
    public List<string> Benefits { get; set; } = [];
    public bool LimitedData { get; set; }//určuje logiku výpočtu procenta shody
}
