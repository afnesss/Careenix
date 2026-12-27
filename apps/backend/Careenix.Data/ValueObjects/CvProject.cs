using System.ComponentModel.DataAnnotations;

namespace Careenix.Data.ValueObjects;

public class CvProject
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = default!;
    public string? Url { get; set; }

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
