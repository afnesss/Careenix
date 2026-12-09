namespace Careenix.Business.Matching;

public static class EducationLevels
{
    private static readonly Dictionary<string, int> Levels = new()
    {
        ["none"] = 0,
        ["basic"] = 1,
        ["secondary"] = 2,
        ["secondary-with-exam"] = 3,
        ["higher-vocational"] = 4,
        ["bachelor"] = 5,
        ["master"] = 6,
        ["doctorate"] = 7,
    };

    public static string[] Satisfied(string? education)
    {
        if (education is null || !Levels.TryGetValue(education, out int userLevel)) return [];

        return [.. Levels.Where(l => l.Value <= userLevel).Select(l => l.Key)];
    }

    public static string? Highest(IEnumerable<string?> levels) =>
        levels
            .OfType<string>()
            .Where(Levels.ContainsKey)
            .MaxBy(l => Levels[l]);
}
