using Careenix.Data.ValueObjects;

namespace Careenix.Business.Services.Ai;

public interface ICvParser
{
    Task<CvParseResult> ParseAsync(string text, CancellationToken ct);
}
