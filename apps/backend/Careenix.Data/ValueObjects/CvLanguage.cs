using System.ComponentModel.DataAnnotations;

namespace Careenix.Data.ValueObjects;

public class CvLanguage
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Code { get; set; } = default!;

    [AllowedValues("a1", "a2", "b1", "b2", "c1", "c2", "native", null)]
    public string? Level { get; set; }
}
