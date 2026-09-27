using System.Text.RegularExpressions;
using Careenix.Jobs.Enums;
using Careenix.Jobs.Extensions;

namespace Careenix.Jobs.Common;

public static class TitleKeywordExtractor
{
    public static readonly Dictionary<string, VacancySeniority> Seniority = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Trainee"] = VacancySeniority.Trainee,
        ["Junior"] = VacancySeniority.Junior,
        ["Medior"] = VacancySeniority.Middle,
        ["Middle"] = VacancySeniority.Middle,
        ["Senior"] = VacancySeniority.Senior,
        ["Head of"] = VacancySeniority.Head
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

    private static TEnum? Extract<TEnum>(Dictionary<string, TEnum> dict, string title) where TEnum : struct, Enum
    {
        var matches = dict
        .Where(pair => Regex.IsMatch(title, $@"\b{Regex.Escape(pair.Key)}\b", RegexOptions.IgnoreCase))
        .Select(pair => pair.Value)
        .Distinct().ToList();

        return matches.Count == 1 ? matches[0] : null;
    }
    public static VacancyEmploymentType? ExtractEmploymentType(string title)
    {
        return Extract(EmploymentType, title);
    }

    public static VacancySeniority? ExtractSeniority(string title)
    {
        return Extract(Seniority, title);
    }

    public static string[] ApplyEmploymentType(string title, string[] existing) => Merge(existing, ExtractEmploymentType(title));
    public static string[] ApplySeniority(string title, string[] existing) => Merge(existing, ExtractSeniority(title));

    private static string[] Merge<TEnum>(string[] existing, TEnum? extracted) where TEnum : struct, Enum
    {
        if (extracted is not { } value)
        {
            return existing;
        }

        var kebab = value.ToKebabCase();
        return existing.Contains(kebab, StringComparer.OrdinalIgnoreCase) ? existing : [.. existing, kebab];
    }
}