using System.Net.Http.Json;
using System.Text.Json;

namespace Careenix.Jobs.Sources.Mpsv;

public class MpsvCodelistProvider(HttpClient http)
{
    private static readonly string[] Codelists =
    [
        "obce",
        "cz-isco",
        "dovednosti",
        "vzdelani-detailni-kategorie",
        "vhodnosti-pro-typ-zamestnance",
        "vzdelani-kkov"
    ];

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly Dictionary<string, Dictionary<string, string>> _lookups = [];

    public async Task PreloadAsync(CancellationToken ct)
    {
        foreach (var codelist in Codelists)
        {
            var root = await http.GetFromJsonAsync<CodelistRoot>($"/od/soubory/ciselniky/{codelist}.json", JsonOptions, ct)
                ?? throw new InvalidOperationException($"MPSV codelist '{codelist}' returned an empty body.");

            _lookups[codelist] = root.Polozky
                .Where(entry => entry.Nazev.Cs is not null)
                .ToDictionary(entry => entry.Id, entry => entry.Nazev.Cs!);
        }
    }

    public string? GetName(string codelist, string? id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return null;
        }

        return _lookups.TryGetValue(codelist, out var lookup) && lookup.TryGetValue(id, out var name)
            ? name
            : null;
    }
}
