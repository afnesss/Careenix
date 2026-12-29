using Careenix.Business.Models;
using Careenix.Data.ValueObjects;

namespace Careenix.Business.Services.Ai;

public interface ICvSuggester
{
    Task<List<CvSuggestion>> SuggestAsync(
        VacancyBriefContent brief,
        ScoredRequirement[] requirements,
        CvContent cv,
        string language,
        CancellationToken ct);
}
