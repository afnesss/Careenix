namespace Careenix.Data.Entities
{
    public class DescriptionBlock
    {
        public required string Type { get; set; }

        public string? Text { get; set; }

        public string[]? Items { get; set; }
    }
}
