namespace Careenix.Data.ValueObjects;

public class CvCustomSection
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Title { get; set; } = default!;
    public List<CvTextItem> Items { get; set; } = [];
}
