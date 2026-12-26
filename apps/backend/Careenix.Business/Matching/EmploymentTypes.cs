namespace Careenix.Business.Matching;

public static class EmploymentTypes
{
    private static readonly Dictionary<string, string[]> Subtypes = new()
    {
        ["part-time"] = ["part-time-dpp", "part-time-dpc"],
    };

    public static string[] Expand(string[] employmentTypes) =>
        [.. employmentTypes
            .SelectMany(type => Subtypes.TryGetValue(type, out var subtypes) ? [type, .. subtypes] : new[] { type })
            .Distinct()];
}
