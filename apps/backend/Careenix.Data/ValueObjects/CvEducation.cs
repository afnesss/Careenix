using System.ComponentModel.DataAnnotations;

namespace Careenix.Data.ValueObjects;

public class CvEducation
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Institution { get; set; } = default!;
    public string? City { get; set; }

    [MaxLength(2)]
    public string? CountryCode { get; set; }

    public string? Degree { get; set; }
    public string? Field { get; set; }

    [AllowedValues("none", "basic", "secondary", "secondary-with-exam",
               "higher-vocational", "bachelor", "master", "doctorate", null)]
    public string? Level { get; set; }

    [RegularExpression(CvPatterns.Date)]
    public string? StartDate { get; set; }

    [RegularExpression(CvPatterns.Date)]
    public string? EndDate { get; set; }

    public bool IsCurrent { get; set; }
}
