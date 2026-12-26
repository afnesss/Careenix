
namespace Careenix.Business.Matching;

public static class SeniorityLevels
{
    private static readonly Dictionary<string, int> Levels = new()
    {
        ["no-experience"] = 0,
        ["trainee"] = 0,
        ["junior"] = 1,
        ["middle"] = 2,
        ["senior"] = 3,
        ["staff"] = 4,
        ["principal"] = 4,
        ["lead"] = 4,
        ["head"] = 5,
    };

    public static string[] Matching(string[] preferred)
    {
        int[] userLevels = [.. preferred.Where(Levels.ContainsKey).Select(p => Levels[p])];

        return [.. Levels.Where(l => userLevels.Contains(l.Value)).Select(l => l.Key)];
    }
}