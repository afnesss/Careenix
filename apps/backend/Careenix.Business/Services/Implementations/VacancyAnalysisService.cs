using Careenix.Business.Services.Ai;
using Careenix.Business.Models;
using Careenix.Data;
using Careenix.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Careenix.Business.Matching;
using Careenix.Business.Exceptions;
using Careenix.Business.Errors;
using Careenix.Data.ValueObjects;

namespace Careenix.Business.Services.Implementations;

public sealed class VacancyAnalysisService(
    CareenixDbContext db,
    ICurrentUser currentUser,
    IVacancyAnalyzer analyzer) : IVacancyAnalysisService
{
    private string UserId => currentUser.UserId;

    private const int LimitedDataMaxFit = 50;

    //kdyz analysis uz existuje
    public async Task<VacancyAnalysisResponse?> GetAsync(Guid vacancyId)
    {
        var analysis = await db.VacancyAnalyses
            .Include(a => a.Cv)
            .Include(a => a.Brief)
            .FirstOrDefaultAsync(a => a.UserId == UserId && a.VacancyId == vacancyId);

        if (analysis is null)
        {
            return null;
        }

        return ToResponse(analysis);
    }

    public async Task<VacancyAnalysisResponse> AnalyzeAsync(Guid vacancyId, Guid cvId, string language, CancellationToken ct)
    {
        var cv = await db.Cv.FirstOrDefaultAsync(c => c.Id == cvId && c.UserId == UserId, ct)
            ?? throw new NotFoundException(ErrorCodes.Cv.NotFound);

        bool hasCredits = await db.Users.AnyAsync(u => u.Id == UserId && u.CreditBalance > 0, ct);
        if (!hasCredits)
            throw new HandledException(ErrorCodes.Credits.NotEnough);

        var brief = await GetOrCreateVacancyBrief(vacancyId, language, ct);
        var vacancy = await db.Vacancies.FirstAsync(v => v.Id == vacancyId, ct);
        var preferences = await db.UserPreferences.FirstOrDefaultAsync(p => p.UserId == UserId, ct);
        var result = await analyzer.AnalyzeCvAsync(
            brief.Content,
            cv.Content,
            new WorkConditions(vacancy.EmploymentType, vacancy.RemoteType, vacancy.City, vacancy.CountryCode, vacancy.Seniority, vacancy.SalaryMin, vacancy.SalaryMax, vacancy.Currency, vacancy.SalaryUnit),
            preferences is null
                ? null
                : new WorkConditions(preferences.EmploymentType, preferences.RemoteType, preferences.City, preferences.CountryCode, preferences.Seniority, preferences.SalaryMin, null, preferences.Currency, null),
            language,
            ct);

        var analysis = await db.VacancyAnalyses.FirstOrDefaultAsync(a => a.UserId == UserId && a.VacancyId == vacancyId, ct);
        if (analysis is null)
        {
            analysis = new VacancyAnalysis { UserId = UserId, VacancyId = vacancyId };
            db.VacancyAnalyses.Add(analysis);
        }

        analysis.Cv = cv;
        analysis.Brief = brief;
        analysis.CvUpdatedAt = cv.UpdatedAt;
        analysis.Language = language;
        analysis.AnalyzedAt = DateTime.UtcNow;
        analysis.Result = result;
        int fitPercent = RequirementScores.CvFitPercent(RequirementScores.ScoreAll(brief.Content, result));
        analysis.CvFitPercent = brief.Content.LimitedData
            ? Math.Min(fitPercent, LimitedDataMaxFit)
            : fitPercent;

        await using var transaction = await db.Database.BeginTransactionAsync(ct);//zavrenaou transakce bez commit ef core automaticky zavre s rollback

        int charged = await db.Users
            .Where(u => u.Id == UserId && u.CreditBalance > 0)
            .ExecuteUpdateAsync(s => s.SetProperty(u => u.CreditBalance, u => u.CreditBalance - 1), ct); //todle dela zmenu hned, neceka na savechangesasync proto potrebujem tx
        if (charged == 0)
            throw new HandledException(ErrorCodes.Credits.NotEnough);

        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);

        return ToResponse(analysis);
    }

    private async Task<VacancyBrief> GetOrCreateVacancyBrief(Guid vacancyId, string language, CancellationToken ct)
    {
        var brief = await db.VacancyBriefs.FirstOrDefaultAsync(b => b.VacancyId == vacancyId && b.Language == language, cancellationToken: ct);

        if (brief is not null)
            return brief;

        var vacancy = await db.Vacancies.FirstOrDefaultAsync(v => v.Id == vacancyId, ct)
            ?? throw new NotFoundException(ErrorCodes.Vacancy.NotFound);

        VacancyBriefContent content = await analyzer.GenerateBriefAsync(vacancy, language, ct);

        brief = new VacancyBrief
        {
            VacancyId = vacancy.Id,
            Language = language,
            Content = content
        };

        db.VacancyBriefs.Add(brief);
        await db.SaveChangesAsync(ct);

        return brief;
    }
    private static VacancyAnalysisResponse ToResponse(VacancyAnalysis analysis)
    {

        return new VacancyAnalysisResponse
        {
            AnalyzedAt = analysis.AnalyzedAt,
            CvFitPercent = analysis.CvFitPercent,
            CvId = analysis.CvId,
            CvName = analysis.Cv.Name,
            IsStale = analysis.Cv.UpdatedAt != analysis.CvUpdatedAt,
            Language = analysis.Language,
            Summary = analysis.Result.Summary,
            SummaryTitle = analysis.Result.SummaryTitle,
            RoleSummary = analysis.Brief.Content.RoleSummary,
            Benefits = analysis.Brief.Content.Benefits.ToArray(),
            Improvements = analysis.Result.Improvements.ToArray(),
            Suggestions = analysis.Suggestions.ToArray(),
            Requirements = RequirementScores.ScoreAll(analysis.Brief.Content, analysis.Result),
            Responsibilities = analysis.Brief.Content.Responsibilities.ToArray(),
            Strengths = analysis.Result.Strengths.ToArray(),

        };
    }
}
