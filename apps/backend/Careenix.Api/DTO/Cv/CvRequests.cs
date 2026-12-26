using System.ComponentModel.DataAnnotations;

namespace Careenix.Api.DTO.Cv;

public sealed class CreateCvRequest
{
    [Required]
    public IFormFile? File { get; set; }

    [MaxLength(100)]
    public string? Name { get; set; }
}

public sealed class RenameCvRequest
{
    [MaxLength(100)]
    public string? Name { get; set; }
}
