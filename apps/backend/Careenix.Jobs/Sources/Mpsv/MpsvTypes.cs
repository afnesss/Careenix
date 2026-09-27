namespace Careenix.Jobs.Sources.Mpsv;

public record MpsvRoot(MpsvOffer[] Polozky);

public record CodelistRef(string Id);
public record CodelistRoot(CodelistEntry[] Polozky);
public record CodelistEntry(string Id, MpsvLocalizedText Nazev);
public record MpsvLocalizedText(string? Cs);
public record MpsvEmployer(string? Ico, string Nazev);
public record MpsvWorkplace(CodelistRef? Obec, string? AdresaText, MpsvPracoviste[]? Pracoviste);
public record MpsvPracoviste(MpsvAddress? Adresa);
public record MpsvAddress(CodelistRef? Obec);
public record MpsvBenefit(CodelistRef Vyhoda, string? Popis);
public record MpsvSkill(CodelistRef Dovednost, string? Popis);
public record MpsvLanguageRequirement(CodelistRef UrovenZnalosti, CodelistRef Jazyk, string? Popis);

public record MpsvOffer(
    string ReferencniCislo,
    DateTime DatumVlozeni,
    DateTime DatumZmeny,
    decimal? MesicniMzdaOd,
    decimal? MesicniMzdaDo,
    double? PocetHodinTydne,
    MpsvLocalizedText PozadovanaProfese,
    DateOnly TerminZahajeniPracovnihoPomeru,
    DateOnly? TerminUkonceniPracovnihoPomeru,
    MpsvLocalizedText? UpresnujiciInformace,
    string? UrlAdresa,
    DateOnly? Expirace,
    CodelistRef? MinPozadovaneVzdelani,
    CodelistRef? Smennost,
    CodelistRef? TypMzdy,
    MpsvWorkplace? MistoVykonuPrace,
    MpsvEmployer? Zamestnavatel,
    CodelistRef ProfeseCzIsco,
    CodelistRef[]? PracovnePravniVztahy,
    MpsvBenefit[]? VyhodyVolnehoMista,
    MpsvSkill[]? PozadovanaDovednost,
    MpsvLanguageRequirement[]? PozadovanaJazykovaZnalost,
    CodelistRef[]? PozadovanePovolani,
    CodelistRef[]? PozadovaneVzdelani,
    CodelistRef[]? VhodnostiPracovnihoMista
);
