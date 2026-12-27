namespace Careenix.Data.ValueObjects;

public class CvTextItem
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Text { get; set; } = default!;
}
