using System.Text;
using Careenix.Data.Constants;
using Careenix.Data.Entities;
using Careenix.Data.ValueObjects;
using Careenix.Jobs.Common;
using Careenix.Jobs.Enums;
using Careenix.Jobs.Extensions;

namespace Careenix.Jobs.Sources.Mpsv;

public class MpsvMapper(MpsvCodelistProvider codelists, DateTime? lastRunAt)
{
    private static readonly Dictionary<string, VacancyEmploymentType> EmploymentTypeMap = new(StringComparer.OrdinalIgnoreCase)
    {
        ["PracovnepravniVztah/plny"] = VacancyEmploymentType.FullTime,
        ["PracovnepravniVztah/zkraceny"] = VacancyEmploymentType.PartTime,
        ["PracovnepravniVztah/dpp"] = VacancyEmploymentType.PartTimeDpp,
        ["PracovnepravniVztah/dpc"] = VacancyEmploymentType.PartTimeDpc,
        ["PracovnepravniVztah/sluzebni"] = VacancyEmploymentType.CivilService
    };

    private static readonly Dictionary<string, VacancyEducation> EducationMap = new(StringComparer.OrdinalIgnoreCase)
    {
        ["VzdelaniDetailniKategorie/bezVzdel"] = VacancyEducation.None,
        ["VzdelaniDetailniKategorie/neuplZakl"] = VacancyEducation.Basic,
        ["VzdelaniDetailniKategorie/zaklPraktSkol"] = VacancyEducation.Basic,
        ["VzdelaniDetailniKategorie/nizsiStred"] = VacancyEducation.Basic,
        ["VzdelaniDetailniKategorie/nizsiStredOdbor"] = VacancyEducation.Secondary,
        ["VzdelaniDetailniKategorie/stredOdbor"] = VacancyEducation.Secondary,
        ["VzdelaniDetailniKategorie/stredOdborVyuc"] = VacancyEducation.Secondary,
        ["VzdelaniDetailniKategorie/usoSMatVyuc"] = VacancyEducation.SecondaryWithExam,
        ["VzdelaniDetailniKategorie/usv"] = VacancyEducation.SecondaryWithExam,
        ["VzdelaniDetailniKategorie/usoSMat"] = VacancyEducation.SecondaryWithExam,
        ["VzdelaniDetailniKategorie/konz"] = VacancyEducation.HigherVocational,
        ["VzdelaniDetailniKategorie/vyssOdbor"] = VacancyEducation.HigherVocational,
        ["VzdelaniDetailniKategorie/bakal"] = VacancyEducation.Bachelor,
        ["VzdelaniDetailniKategorie/vysoka"] = VacancyEducation.Master,
        ["VzdelaniDetailniKategorie/doktor"] = VacancyEducation.Doctorate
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
        var cityId = offer.MistoVykonuPrace?.Obec?.Id ?? offer.MistoVykonuPrace?.Pracoviste?.FirstOrDefault()?.Adresa?.Obec?.Id;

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
                cityId),
            City = cityId is { } city ? [codelists.GetName("obce", city) ?? city] : [],
            LocationRaw = offer.MistoVykonuPrace?.AdresaText,
            CountryCode = ["CZ"],
            Category = offer.ProfeseCzIsco is null
                ? []
                : [codelists.GetName("cz-isco", offer.ProfeseCzIsco.Id) ?? offer.ProfeseCzIsco.Id],
            EmploymentType = offer.PracovnePravniVztahy?
                .Select(r => EmploymentTypeMap.TryGetValue(r.Id, out var type) ? type.ToKebabCase() : r.Id)
                .ToArray() ?? [],
            Technologies = offer.PozadovanaDovednost?
                .Select(s => codelists.GetName("dovednosti", s.Dovednost.Id) ?? s.Dovednost.Id)
                .ToArray() ?? [],
            Language = offer.PozadovanaJazykovaZnalost?
                .Select(l => new LanguageRequirement { Language = l.Jazyk.Id, Level = l.UrovenZnalosti.Id })
                .ToList() ?? [],
            Education = offer.MinPozadovaneVzdelani is { } vzdelaniId && EducationMap.TryGetValue(vzdelaniId.Id, out var education)
                ? education.ToKebabCase()
                : null,
            OriginalLanguage = "cs",
            SalaryMin = (int?)offer.MesicniMzdaOd,
            SalaryMax = (int?)offer.MesicniMzdaDo,
            Currency = VacancyCurrency.CZK.ToString(),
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

    private static readonly TimeSpan EuresSyncLag = TimeSpan.FromDays(30);

    private static string BuildExternalUrl(MpsvOffer offer)
    {
        if (!string.IsNullOrWhiteSpace(offer.UrlAdresa))
        {
            return offer.UrlAdresa;
        }

        if (offer.DatumVlozeni >= DateTime.UtcNow - EuresSyncLag)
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

        var obory = offer.PozadovaneVzdelani?
            .Select(o => codelists.GetName("vzdelani-kkov", o.Id) ?? o.Id)
            .ToArray() ?? [];

        if (obory.Length > 0)
        {
            blocks.Add(new DescriptionBlock { Type = "paragraph", Text = $"Požadovaný obor vzdělání: {string.Join(", ", obory)}" });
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
