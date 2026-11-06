using Careenix.Business.Models;
using Careenix.Data;
using Careenix.Data.Entities;
using Careenix.Data.Enums;
using Microsoft.EntityFrameworkCore;

namespace Careenix.Business.Services.Implementations;

public sealed class CvService(CareenixDbContext db) : ICvService
{

    public async Task<CvModel?> GetAsync(string userId)
    {
        var cv = await db.Cv.FirstOrDefaultAsync(cv => cv.UserId == userId);

        if (cv is null)
        {
            return null;
        }

        return ToModel(cv);
    }

    public async Task<CvModel> UpsertAsync(string userId, CvModel cvModel)
    {
        var existing = await db.Cv.FirstOrDefaultAsync(cv => cv.UserId == userId);

        if (existing is null)
        {
            existing = new Cv { UserId = userId };
            db.Cv.Add(existing);
        }
        existing.UpdatedAt = DateTime.UtcNow;
        ApplyTo(existing, cvModel);

        await db.SaveChangesAsync();
        return ToModel(existing);
    }

    public async Task DeleteAsync(string userId)
    {
        var existing = await db.Cv.FirstOrDefaultAsync(cv => cv.UserId == userId);

        if (existing is null)
        {
            return;
        }

        db.Cv.Remove(existing);
        await db.SaveChangesAsync();
    }

    public async Task<BaseCvSummary[]> GetBaseListAsync(string userId)
    {
        return await db.Cv
            .Where(cv => cv.UserId == userId && cv.Kind == CvKind.Base)
            .OrderByDescending(cv => cv.UpdatedAt ?? cv.CreatedAt)
            .Select(cv => new BaseCvSummary(
                cv.Id,
                cv.Name,
                cv.CreatedAt,
                cv.UpdatedAt ?? cv.CreatedAt,
                cv.OptimizedCvs.Count))
            .ToArrayAsync();
    }

    public async Task<OptimizedCvSummary[]> GetOptimizedListAsync(string userId)
    {
        return await db.Cv
            .Where(cv => cv.UserId == userId && cv.Kind == CvKind.Optimized)
            .OrderByDescending(cv => cv.UpdatedAt ?? cv.CreatedAt)
            .Select(cv => new OptimizedCvSummary(
                cv.Id,
                cv.Name,
                cv.VacancyId,
                cv.Vacancy == null ? null : cv.Vacancy.Title,
                cv.Vacancy == null ? null : cv.Vacancy.Company,
                cv.MatchPercent,
                cv.BaseCv == null ? null : new CvReference(cv.BaseCv.Id, cv.BaseCv.Name, cv.BaseCv.CreatedAt),
                cv.UpdatedAt ?? cv.CreatedAt))
            .ToArrayAsync();
    }
    private static CvModel ToModel(Cv entity) => new()
    {
        Personal = entity.Personal,
        Content = entity.Content,
        TemplateId = entity.TemplateId
    };

    private static void ApplyTo(Cv cv, CvModel cvModel)
    {
        cv.Content = cvModel.Content;
        cv.Personal = cvModel.Personal;
        cv.TemplateId = cvModel.TemplateId;
    }
}
