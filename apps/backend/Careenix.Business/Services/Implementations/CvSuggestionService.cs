using Careenix.Business.Errors;
using Careenix.Business.Exceptions;
using Careenix.Business.Matching;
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
            .Include(a => a.Brief)
            .Where(a => a.UserId == UserId && a.VacancyId == vacancyId && a.CvId == cvId && a.Language == language)
            .FirstOrDefaultAsync(ct);

        if (analysis is null)
        {
            throw new NotFoundException(ErrorCodes.Vacancy.AnalysisNotFound);
        }

        if (analysis.Cv.UpdatedAt != analysis.CvUpdatedAt)
        {
            throw new ConflictException(ErrorCodes.Vacancy.AnalysisStale);
        }

        var requirements = RequirementScores.ScoreAll(analysis.Brief.Content, analysis.Result);
        var suggestions = await suggester.SuggestAsync(analysis.Brief.Content, requirements, analysis.Cv.Content, language, ct);

        analysis.Suggestions = suggestions;
        await db.SaveChangesAsync(ct);

        return suggestions;
    }

    public async Task DeleteAsync(Guid vacancyId, string[] suggestionIds, CancellationToken ct)
    {
        var analysis = await db.VacancyAnalyses
            .FirstOrDefaultAsync(a => a.UserId == UserId && a.VacancyId == vacancyId, ct)
            ?? throw new NotFoundException(ErrorCodes.Vacancy.AnalysisNotFound);

        analysis.Suggestions.RemoveAll(s => suggestionIds.Contains(s.Id));
        await db.SaveChangesAsync(ct);
    }
}
