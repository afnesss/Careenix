using System.Text;
using Careenix.Data.Constants;
using Careenix.Data.Entities;
using Careenix.Data.ValueObjects;
using Careenix.Jobs.Common;

namespace Careenix.Jobs.Sources.Mpsv;

public class MpsvMapper(MpsvCodelistProvider codelists, DateTime? lastRunAt)
{
    private static readonly Dictionary<string, string> EmploymentTypeMap = new(StringComparer.OrdinalIgnoreCase)
    {
        ["PracovnepravniVztah/plny"] = "full-time",
        ["PracovnepravniVztah/zkraceny"] = "part-time",
        ["PracovnepravniVztah/dpp"] = "part-time (dpp)",
        ["PracovnepravniVztah/dpc"] = "part-time (dpc)",
        ["PracovnepravniVztah/sluzebni"] = "civil-service"
    };

    public Vacancy? Map(MpsvOffer offer)
    {
        if (string.IsNullOrWhiteSpace(offer.ReferencniCislo))
        {
            return null;
        }

        if (lastRunAt is not null && offer.DatumZmeny <= lastRunAt)
        {
            return null;
        }

        var descriptionBlocks = BuildDescriptionBlocks(offer, codelists);
        var descriptionText = string.Join('\n', descriptionBlocks.SelectMany(b => b.Items ?? [b.Text!]));

        return new Vacancy
        {
            SourceKey = VacancySources.Mpsv.Key,
            ExternalId = offer.ReferencniCislo,
            ExternalUrl = BuildExternalUrl(offer),
            Title = offer.PozadovanaProfese?.Cs ?? string.Empty,
            DescriptionBlocks = descriptionBlocks,
            DescriptionText = descriptionText,
            Company = offer.Zamestnavatel?.Nazev,
            DedupHash = DedupHasher.Build(
                offer.Zamestnavatel?.Ico ?? offer.Zamestnavatel?.Nazev,
                offer.PozadovanaProfese?.Cs,
                offer.MistoVykonuPrace?.Obec?.Id),
            City = codelists.GetName("obce", offer.MistoVykonuPrace?.Obec?.Id) is { } city ? [city] : [],
            LocationRaw = offer.MistoVykonuPrace?.AdresaText,
            CountryCode = ["CZ"],
            Category = offer.ProfeseCzIsco is null
                ? []
                : [codelists.GetName("cz-isco", offer.ProfeseCzIsco.Id) ?? offer.ProfeseCzIsco.Id],
            EmploymentType = offer.PracovnePravniVztahy?
                .Select(r => EmploymentTypeMap.TryGetValue(r.Id, out var type) ? type : r.Id)
                .ToArray() ?? [],
            Technologies = offer.PozadovanaDovednost?
                .Select(s => codelists.GetName("dovednosti", s.Dovednost.Id) ?? s.Dovednost.Id)
                .ToArray() ?? [],
            Language = offer.PozadovanaJazykovaZnalost?
                .Select(l => new LanguageRequirement { Language = l.Jazyk.Id, Level = l.UrovenZnalosti.Id })
                .ToList() ?? [],
            SalaryMin = (int?)offer.MesicniMzdaOd,
            SalaryMax = (int?)offer.MesicniMzdaDo,
            Currency = "CZK",
            SalaryUnit = offer.TypMzdy?.Id switch
            {
                "TypMzdy/mesic" => "month",
                "TypMzdy/hodina" => "hour",
                _ => null
            },
            PostedAt = offer.DatumVlozeni,
            IsActive = offer.Expirace is null || offer.Expirace.Value >= DateOnly.FromDateTime(DateTime.UtcNow)

        };
    }

    private static string BuildExternalUrl(MpsvOffer offer)
    {
        //link format is not documented, found it by testing records against eures

        if (!string.IsNullOrWhiteSpace(offer.UrlAdresa))
        {
            return offer.UrlAdresa;
        }

        if (string.IsNullOrWhiteSpace(offer.ReferencniCislo))
        {
            return "https://up.gov.cz/volna-mista-v-cr";
        }

        var token = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{offer.ReferencniCislo} 6")).TrimEnd('=');
        return $"https://europa.eu/eures/portal/jv-se/jv-details/{token}?jvDisplayLanguage=cs";
    }

    private static List<DescriptionBlock> BuildDescriptionBlocks(MpsvOffer offer, MpsvCodelistProvider codelists)
    {
        List<DescriptionBlock> blocks =
        [
            new DescriptionBlock
            {
                Type = "paragraph",
                Text = $"Termín zahájení pracovního poměru: {offer.TerminZahajeniPracovnihoPomeru:d.M.yyyy}"
            }
        ];

        var vzdelani = codelists.GetName("vzdelani-detailni-kategorie", offer.MinPozadovaneVzdelani?.Id);

        if (vzdelani is not null)
        {
            blocks.Add(new DescriptionBlock { Type = "paragraph", Text = $"Minimální požadované vzdělání: {vzdelani}" });
        }

        var vhodnosti = offer.VhodnostiPracovnihoMista?
            .Select(v => codelists.GetName("vhodnosti-pro-typ-zamestnance", v.Id) ?? v.Id)
            .ToArray() ?? [];

        if (vhodnosti.Length > 0)
        {
            blocks.Add(new DescriptionBlock { Type = "paragraph", Text = $"Vhodné pro: {string.Join(", ", vhodnosti)}" });
        }

        var informace = ContactInfoRemover.Remove(offer.UpresnujiciInformace?.Cs);

        if (!string.IsNullOrWhiteSpace(informace))
        {
            blocks.Add(new DescriptionBlock { Type = "paragraph", Text = informace });
        }

        var benefitLines = offer.VyhodyVolnehoMista?
            .Where(b => !string.IsNullOrWhiteSpace(b.Popis))
            .Select(b => b.Popis!)
            .ToArray() ?? [];

        if (benefitLines.Length > 0)
        {
            blocks.Add(new DescriptionBlock { Type = "list", Items = benefitLines });
        }

        return blocks;
    }
}
