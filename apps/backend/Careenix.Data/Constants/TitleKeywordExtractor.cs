using System.Text.RegularExpressions;
using Careenix.Data.Enums;
using Careenix.Data.Extentions;

namespace Careenix.Data.Constants;

public static class TitleKeywordExtractor
{
    public static readonly Dictionary<string, VacancySeniority> Seniority = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Trainee"] = VacancySeniority.Trainee,
        ["Graduate"] = VacancySeniority.NoExperience,
        ["Fresher"] = VacancySeniority.NoExperience,
        ["Entry-level"] = VacancySeniority.Junior,
        ["Junior"] = VacancySeniority.Junior,
        ["Medior"] = VacancySeniority.Middle,
        ["Middle"] = VacancySeniority.Middle,
        ["Mid"] = VacancySeniority.Middle,
        ["Senior"] = VacancySeniority.Senior,
        ["Sr"] = VacancySeniority.Senior,
        ["Staff"] = VacancySeniority.Staff,
        ["Principal"] = VacancySeniority.Principal,
        ["Lead"] = VacancySeniority.Lead,
        ["Leader"] = VacancySeniority.Lead,
        ["Vedoucí"] = VacancySeniority.Lead,
        ["Head"] = VacancySeniority.Head
    };

    public static readonly Dictionary<string, VacancyEmploymentType> EmploymentType = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Full Time"] = VacancyEmploymentType.FullTime,
        ["Part Time"] = VacancyEmploymentType.PartTime,
        ["Freelance"] = VacancyEmploymentType.Freelance,
        ["Temporary"] = VacancyEmploymentType.Temporary,
        ["Internship"] = VacancyEmploymentType.Internship,
        ["Intern"] = VacancyEmploymentType.Internship,
        ["Volunteer"] = VacancyEmploymentType.Volunteer,
        ["Voluntary"] = VacancyEmploymentType.Volunteer
    };

    private static List<TEnum>? Extract<TEnum>(Dictionary<string, TEnum> dict, string title) where TEnum : struct, Enum
    {
        var matches = dict
        .Where(pair => Regex.IsMatch(title, $@"\b{Regex.Escape(pair.Key)}\b", RegexOptions.IgnoreCase))
        .Select(pair => pair.Value)
        .Distinct().ToList();

        return matches;
    }
    public static List<VacancyEmploymentType>? ExtractEmploymentType(string title)
    {
        return Extract(EmploymentType, title);
    }

    public static List<VacancySeniority>? ExtractSeniority(string title)
    {
        return Extract(Seniority, title);
    }
    public static string[] ApplyEmploymentType(string title, string[] existing) => Merge(existing, ExtractEmploymentType(title));
    public static string[] ApplySeniority(string title, string[] existing) => Merge(existing, ExtractSeniority(title));

    private static string[] Merge<TEnum>(string[] existing, List<TEnum>? extracted) where TEnum : struct, Enum
    {
        if (extracted is null)
        {
            return existing;
        }

        var newValues = extracted
            .Select(value => value.ToKebabCase())
            .Where(kebab => !existing.Contains(kebab, StringComparer.OrdinalIgnoreCase));

        return [.. existing, .. newValues];
    }
}