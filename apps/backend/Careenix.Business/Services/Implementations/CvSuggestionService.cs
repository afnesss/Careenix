using Careenix.Business.Errors;
using Careenix.Business.Exceptions;
using Careenix.Business.Services.Ai;
using Careenix.Data;
using Careenix.Data.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace Careenix.Business.Services.Implementations;

public sealed class CvSuggestionService(
    CareenixDbContext db,
    ICurrentUser currentUser,
    ICvSuggester suggester) : ICvSuggestionService
{
    private string UserId => currentUser.UserId;

    public async Task<List<CvSuggestion>> GenerateAsync(Guid vacancyId, Guid cvId, string language, CancellationToken ct)
    {
        var analysis = await db.VacancyAnalyses
            .Include(a => a.Cv)
            .Where(a => a.UserId == UserId && a.VacancyId == vacancyId && a.CvId == cvId && a.Language == language)
            .FirstOrDefaultAsync(ct);

        if (analysis is null)
        {
            throw new NotFoundException(ErrorCodes.Vacancy.AnalysisNotFound);
        }

        suggester.SuggestAsync(analysis.Brief.Content, analysis.Result.Requirements, analysis.Cv.Content, language, ct);
    }

    public Task DeleteAsync(Guid vacancyId, string[] suggestionIds, CancellationToken ct)
    {
        throw new NotImplementedException();
    }
}
