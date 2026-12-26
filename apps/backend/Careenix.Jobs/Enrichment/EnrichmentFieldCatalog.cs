using Careenix.Data.Entities;

namespace Careenix.Jobs.Enrichment;

public class EnrichmentFieldCatalog
{
    private IReadOnlyDictionary<string, EnrichmentField> _fields = new Dictionary<string, EnrichmentField>();
    public void Load(IEnumerable<EnrichmentField> fields) =>
        _fields = fields.ToDictionary(field => field.Name);

    public EnrichmentField Get(string name) =>
        _fields.TryGetValue(name, out var field)
            ? field
            : throw new InvalidOperationException($"Enrichment field '{name}' not found in database.");
}