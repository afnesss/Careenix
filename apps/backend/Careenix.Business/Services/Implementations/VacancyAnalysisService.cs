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
        var result = await analyzer.AnalyzeCvAsync(brief.Content, cv.Content, language, ct);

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
        analysis.CvFitPercent = RequirementScores.CvFitPercent(ScoreRequirements(brief.Content, result));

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

        VacancyBriefContent content = await analyzer.GenerateBriefAsync(vacancy.Title, vacancy.DescriptionText, language, ct);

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
    private static ScoredRequirement[] ScoreRequirements(VacancyBriefContent brief, CvAnalysisResult result)
    {
        var assessments = result.Requirements.ToDictionary(a => a.Id);

        return brief.Requirements
            .Select(requirement =>
            {
                var assessment = assessments[requirement.Id];
                int score = RequirementScores.Score(assessment.Status, requirement.MinYears, assessment.CvYears);
                return (requirement, assessment, score);
            })
            .OrderByDescending(item => item.score)
            .Select(item => new ScoredRequirement(
                item.requirement.Id,
                item.requirement.Text,
                item.requirement.Importance,
                item.requirement.MinYears,
                item.assessment.CvYears,
                item.assessment.Evidence,
                item.score,
                RequirementScores.StatusFromScore(item.score)))
            .ToArray();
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
            Requirements = ScoreRequirements(analysis.Brief.Content, analysis.Result),
            Responsibilities = analysis.Brief.Content.Responsibilities.ToArray(),
            Strengths = analysis.Result.Strengths.ToArray(),

        };
    }
}
