using Careenix.Data.ValueObjects;

namespace Careenix.Business.Models;

public sealed class CvResponse
{
    public Guid Id { get; init; }
    public string? Name { get; init; }
    public CvPersonal Personal { get; init; } = default!;
    public CvContent Content { get; init; } = default!;
    public string TemplateId { get; init; } = default!;
}
