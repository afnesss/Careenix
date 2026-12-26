
using Careenix.Business.Models;

namespace Careenix.Business.Matching;

public sealed record MatchWeights(
    int DesiredRole,
    int Industry,
    int Country,
    int City,
    int Seniority,
    int Language,
    int EmploymentType,
    int RemoteType,
    int Technologies,
    int Salary,
    int Education)
{
    public static readonly MatchWeights OtherRemoteType = new(
        DesiredRole: 80,
        Industry: 60,
        Country: 0,
        City: 50,
        Seniority: 55,
        Language: 55,
        EmploymentType: 55,
        RemoteType: 45,
        Technologies: 45,
        Salary: 30,
        Education: 20);
    // every value is maximum for the field (if there are more technologies, max amout of points is still 45)

    public static readonly MatchWeights RemoteOnly = new(
        DesiredRole: 100,
        Industry: 60,
        Country: 35,
        City: 10,
        Seniority: 55,
        Language: 55,
        EmploymentType: 50,
        RemoteType: 0,
        Technologies: 45,
        Salary: 30,
        Education: 20);

    public int Total =>
        DesiredRole + Industry + Country + City + Seniority + Language +
        EmploymentType + RemoteType + Technologies + Salary + Education;

    public MatchWeights For(Preferences preferences, string[] matchingSeniority, string[] satisfiedEducation, string[] satisfiedLanguage) => this with
    {
        DesiredRole = preferences.DesiredRoles.Length == 0 ? 0 : DesiredRole,
        Industry = preferences.IndustryGroup.Length == 0 ? 0 : Industry,
        Country = preferences.CountryCode.Length == 0 ? 0 : Country,
        City = preferences.City.Length == 0 ? 0 : City,
        Seniority = matchingSeniority.Length == 0 ? 0 : Seniority,
        Language = satisfiedLanguage.Length == 0 ? 0 : Language,
        EmploymentType = preferences.EmploymentType.Length == 0 ? 0 : EmploymentType,
        RemoteType = preferences.RemoteType.Length == 0 ? 0 : RemoteType,
        Technologies = preferences.Technologies.Length == 0 ? 0 : Technologies,
        Salary = preferences.SalaryMin is null ? 0 : Salary,
        Education = satisfiedEducation.Length == 0 ? 0 : Education,
    };

    public static bool IsRemoteOnly(string[] remoteType) => remoteType is ["remote"];

    private const int FullTechnologiesMatches = 3;

    public static int TechnologiesCap(string[] preferred) => Math.Min(FullTechnologiesMatches, preferred.Length);

    public static decimal PerItem(int weight, int cap) =>
        cap == 0 ? 0m : Math.Round((decimal)weight / cap, 4);
}
