using Careenix.Jobs.Enums;
using Careenix.Data.Enums;

namespace Careenix.Jobs.Sources.Mpsv;

internal static class MpsvDictionaries
{
    public static readonly Dictionary<string, VacancyEmploymentType> EmploymentTypeMap = new(StringComparer.OrdinalIgnoreCase)
    {
        ["PracovnepravniVztah/plny"] = VacancyEmploymentType.FullTime,
        ["PracovnepravniVztah/zkraceny"] = VacancyEmploymentType.PartTime,
        ["PracovnepravniVztah/dpp"] = VacancyEmploymentType.PartTimeDpp,
        ["PracovnepravniVztah/dpc"] = VacancyEmploymentType.PartTimeDpc,
        ["PracovnepravniVztah/sluzebni"] = VacancyEmploymentType.CivilService
    };

    public static readonly Dictionary<string, VacancyEducation> EducationMap = new(StringComparer.OrdinalIgnoreCase)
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

    public static readonly Dictionary<string, string?> LanguageMap = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Jazyk/anJ"] = "en",
        ["Jazyk/ceJ"] = "cs",
        ["Jazyk/frJ"] = "fr",
        ["Jazyk/itJ"] = "it",
        ["Jazyk/japJ"] = "ja",
        ["Jazyk/latJ"] = "la",
        ["Jazyk/madJ"] = "hu",
        ["Jazyk/nemJ"] = "de",
        ["Jazyk/polJ"] = "pl",
        ["Jazyk/portJ"] = "pt",
        ["Jazyk/rusJ"] = "ru",
        ["Jazyk/sloJ"] = "sk",
        ["Jazyk/spJ"] = "es",
        ["Jazyk/jiny"] = null,
        ["Jazyk/arJ"] = "ar",
        ["Jazyk/cinJ"] = "zh",
        ["Jazyk/hebJ"] = "he",
        ["Jazyk/makJ"] = "mk",
        ["Jazyk/turJ"] = "tr",
        ["Jazyk/ukrJ"] = "uk",
        ["Jazyk/uzbJ"] = "uz",
        ["Jazyk/vietJ"] = "vi"
    };
}
