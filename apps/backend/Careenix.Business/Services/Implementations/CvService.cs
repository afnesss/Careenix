using Careenix.Business.Models;
using Careenix.Data;
using Careenix.Data.Entities;
using Careenix.Data.Enums;
using Microsoft.EntityFrameworkCore;

namespace Careenix.Business.Services.Implementations;

public sealed class CvService(CareenixDbContext db) : ICvService
{

    public async Task<CvResponse?> GetAsync(string userId, Guid id)
    {
        var cv = await FindAsync(userId, id);

        if (cv is null)
        {
            return null;
        }

        return ToResponse(cv);
    }

    public async Task<CvResponse> CreateAsync(string userId, CvModel cvModel)
    {
        var cv = new Cv { Id = Guid.CreateVersion7(), UserId = userId, Kind = CvKind.Base };
        ApplyTo(cv, cvModel);
        db.Cv.Add(cv);

        await db.SaveChangesAsync();
        return ToResponse(cv);
    }

    public async Task<CvResponse?> UpdateAsync(string userId, Guid id, CvModel cvModel)
    {
        var existing = await FindAsync(userId, id);

        if (existing is null)
        {
            return null;
        }

        existing.UpdatedAt = DateTime.UtcNow;
        ApplyTo(existing, cvModel);

        await db.SaveChangesAsync();
        return ToResponse(existing);
    }

    public async Task<bool> RenameAsync(string userId, Guid id, string? name)
    {
        var existing = await FindAsync(userId, id);

        if (existing is null)
        {
            return false;
        }

        existing.Name = ResolveName(existing, name);
        existing.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(string userId, Guid id)
    {
        var existing = await FindAsync(userId, id);

        if (existing is null)
        {
            return false;
        }

        db.Cv.Remove(existing);
        await db.SaveChangesAsync();
        return true;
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
                cv.OptimizedCvs.Count,
                cv.Personal,
                cv.Content,
                cv.TemplateId))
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
                cv.Vacancy == null ? null : cv.Vacancy.ExternalUrl,
                cv.Vacancy == null ? null : cv.Vacancy.Company,
                cv.Vacancy == null ? null : cv.Vacancy.CompanyLogoUrl,
                cv.MatchPercent,
                cv.BaseCv == null ? null : new CvReference(cv.BaseCv.Id, cv.BaseCv.Name, cv.BaseCv.CreatedAt),
                cv.UpdatedAt ?? cv.CreatedAt,
                cv.Personal,
                cv.Content,
                cv.TemplateId))
            .ToArrayAsync();
    }

    private Task<Cv?> FindAsync(string userId, Guid id) =>
        db.Cv.FirstOrDefaultAsync(cv => cv.Id == id && cv.UserId == userId);

    private static CvResponse ToResponse(Cv entity) => new()
    {
        Id = entity.Id,
        Name = entity.Name,
        Personal = entity.Personal,
        Content = entity.Content,
        TemplateId = entity.TemplateId
    };

    private static void ApplyTo(Cv cv, CvModel cvModel)
    {
        cv.Name = ResolveName(cv, cvModel.Name);
        cv.Content = cvModel.Content!;
        cv.Personal = cvModel.Personal!;
        cv.TemplateId = cvModel.TemplateId!;
    }

    private static string ResolveName(Cv cv, string? name) =>
        string.IsNullOrWhiteSpace(name)
            ? (cv.CreatedAt == default ? DateTime.UtcNow : cv.CreatedAt).ToString("dd.MM.yyyy")
            : name.Trim();
}
