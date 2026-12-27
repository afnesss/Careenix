using System.ComponentModel.DataAnnotations;

namespace Careenix.Data.ValueObjects;

public class CvPersonal
{
    public string FullName { get; set; } = default!;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? City { get; set; }

    [MaxLength(2)]
    public string? CountryCode { get; set; }

    public List<CvLink> Links { get; set; } = [];
}
