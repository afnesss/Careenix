namespace Careenix.Data.Entities;

public class EnrichmentField
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public required string PromptFragment { get; set; }

    public required string SchemaFragment { get; set; }
}
