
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

    //if user has junior in preferred, middle - is more relevant than senior or lead even though other fields match more
    public static (string[] Exact, string[] Near) Expand(string[] preferred)
    {
        int[] userLevels = [.. preferred.Where(Levels.ContainsKey).Select(p => Levels[p])];

        string[] exact = [.. preferred.Where(Levels.ContainsKey)];
        //exact kdyz je to stejne cislo, near kdyz to neni exact a kdyz abs je <= 1 
        // napr junior middle
        // no experience - senior => hodnota 3, daleko, takze to odfiltrujeme
        string[] near = [.. Levels.Where(l => !exact.Contains(l.Key) && userLevels.Any(u => Math.Abs(u - l.Value) <= 1)).Select(l => l.Key)];

        return (exact, near);
    }
}