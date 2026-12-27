namespace Careenix.Data.ValueObjects;

public class CvSkillGroup
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Title { get; set; } = default!;
    public List<string> Skills { get; set; } = [];
}
