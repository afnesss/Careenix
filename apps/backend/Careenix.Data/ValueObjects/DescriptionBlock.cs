namespace Careenix.Data.ValueObjects;

public class DescriptionBlock
{
    public string Type { get; set; } = default!;
    public string? Text { get; set; }
    public string[]? Items { get; set; }
}
