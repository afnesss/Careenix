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
    public Vacancy? Map(MpsvOffer offer)
    {
        if (string.IsNullOrWhiteSpace(offer.ReferencniCislo)
        || lastRunAt is not null && offer.DatumZmeny <= lastRunAt)
        {
            return null;
        }
        string[] industryGroup = [];
        if (offer.ProfeseCzIsco is { Id: { } iscoId }
            && iscoId.Split('/') is [_, var code]
            && code.Length >= 3)
        {
            if (!IscoCategories.NameByCode.ContainsKey(code[..3]))
            {
                return null;
            }

            industryGroup = [code[..3]];
        }

        var descriptionBlocks = BuildDescriptionBlocks(offer, codelists);
        var descriptionText = string.Join('\n', descriptionBlocks.SelectMany(b => b.Items ?? [b.Text!]));
        var cityId = offer.MistoVykonuPrace?.Obec?.Id ?? offer.MistoVykonuPrace?.Pracoviste?.FirstOrDefault()?.Adresa?.Obec?.Id;

        return new Vacancy
        {
            SourceKey = VacancySources.Mpsv.Key,
            ExternalId = offer.ReferencniCislo,
            ExternalUrl = BuildExternalUrl(offer),
            Title = GenderMarkerRemover.Remove(offer.PozadovanaProfese?.Cs),
            DescriptionBlocks = descriptionBlocks,
            DescriptionText = descriptionText,
            Company = offer.Zamestnavatel?.Nazev,
            CompanyExternalId = offer.Zamestnavatel?.Ico,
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
            IndustryGroup = industryGroup,
            EmploymentType = offer.PracovnePravniVztahy?
                .Select(r => MpsvDictionaries.EmploymentTypeMap.TryGetValue(r.Id, out var type) ? type.ToKebabCase() : r.Id)
                .ToArray() ?? [],
            Language = offer.PozadovanaJazykovaZnalost?
                .Select(l => MpsvDictionaries.LanguageMap.TryGetValue(l.Jazyk.Id, out var lang) ? lang : null)
                .Where(lang => lang is not null)
                .Select(lang => new LanguageRequirement { Language = lang!, Level = null })
                .ToList() ?? [],
            Education = offer.MinPozadovaneVzdelani is { } vzdelaniId && MpsvDictionaries.EducationMap.TryGetValue(vzdelaniId.Id, out var education)
                ? education.ToKebabCase()
                : null,
            OriginalLanguage = "cs",
            SalaryMin = offer.MesicniMzdaOd,
            SalaryMax = offer.MesicniMzdaDo,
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

        var dovednosti = offer.PozadovanaDovednost?
            .Where(d => d.Dovednost.Id is not ("Dovednost/A" or "Dovednost/B"))
            .Select(d => codelists.GetName("dovednosti", d.Dovednost.Id) ?? d.Dovednost.Id)
            .ToArray() ?? [];

        if (dovednosti.Length > 0)
        {
            blocks.Add(new DescriptionBlock { Type = "paragraph", Text = $"Požadované dovednosti: {string.Join(", ", dovednosti)}" });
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
