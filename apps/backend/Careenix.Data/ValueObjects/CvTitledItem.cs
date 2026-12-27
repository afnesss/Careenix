using System.ComponentModel.DataAnnotations;

namespace Careenix.Data.ValueObjects;

public class CvTitledItem
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = default!;
    public string? Issuer { get; set; }

    [RegularExpression(CvPatterns.Date)]
    public string? Date { get; set; }

    public string? Url { get; set; }
    public string? Description { get; set; }
}
