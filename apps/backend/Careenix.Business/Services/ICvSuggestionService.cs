using Careenix.Data.ValueObjects;

namespace Careenix.Business.Services;

public interface ICvSuggestionService
{
    Task<List<CvSuggestion>> GenerateAsync(Guid vacancyId, Guid cvId, string language, CancellationToken ct);
    Task DeleteAsync(Guid vacancyId, string[] suggestionIds, CancellationToken ct);
}
