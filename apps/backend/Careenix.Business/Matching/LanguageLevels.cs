namespace Careenix.Business.Matching;

public static class LanguageLevels
{
    private static readonly Dictionary<string, int> Levels = new()
    {
        ["a1"] = 1,
        ["a2"] = 2,
        ["b1"] = 3,
        ["b2"] = 4,
        ["c1"] = 5,
        ["c2"] = 6,
        ["native"] = 7,
    };

    public static (string[] Satisfied, string[] Near) Satisfied(string[] language)
    {
        List<string> satisfiedMatch = [];
        List<string> near = [];
        foreach (var lang in language)
        {
            switch (lang.Split('-', 2))
            {
                case [var code]:
                    satisfiedMatch.Add(code);
                    near.AddRange(Levels.Keys.Select(l => $"{code}-{l}"));
                    break;
                case [var code, var level] when Levels.TryGetValue(level, out var levelValue):
                    satisfiedMatch.Add(code);
                    satisfiedMatch.AddRange(Levels.Where(l => l.Value <= levelValue).Select(l => $"{code}-{l.Key}"));
                    near.AddRange(Levels.Where(l => l.Value - levelValue == 1).Select(l => $"{code}-{l.Key}"));
                    break;
            }
        }
        return ([.. satisfiedMatch], [.. near]);
    }
}
