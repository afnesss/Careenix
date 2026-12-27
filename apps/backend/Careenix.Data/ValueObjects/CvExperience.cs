using System.ComponentModel.DataAnnotations;

namespace Careenix.Data.ValueObjects;

public class CvExperience
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Title { get; set; } = default!;
    public string Company { get; set; } = default!;
    public string? City { get; set; }

    [MaxLength(2)]
    public string? CountryCode { get; set; }

    public bool IsRemote { get; set; }

    [RegularExpression(CvPatterns.Date)]
    public string? StartDate { get; set; }

    [RegularExpression(CvPatterns.Date)]
    public string? EndDate { get; set; }

    public bool IsCurrent { get; set; }
    public string? Description { get; set; }
    public List<CvTextItem> Highlights { get; set; } = [];
    public string[] Technologies { get; set; } = [];
    public string[] Domains { get; set; } = [];
}
