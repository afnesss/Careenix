using Careenix.Business.Errors;
using Careenix.Business.Exceptions;
using Careenix.Business.Models;
using Careenix.Data;
using Careenix.Data.Entities;
using Careenix.Data.Enums;
using Microsoft.EntityFrameworkCore;

namespace Careenix.Business.Services.Implementations;

public sealed class CvService(CareenixDbContext db) : ICvService
{

    public async Task<CvResponse> GetAsync(string userId, Guid id)
    {
        var cv = await GetOwnedAsync(userId, id);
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

    public async Task<CvResponse> UpdateAsync(string userId, Guid id, CvModel cvModel)
    {
        var existing = await GetOwnedAsync(userId, id);

        existing.UpdatedAt = DateTime.UtcNow;
        ApplyTo(existing, cvModel);

        await db.SaveChangesAsync();
        return ToResponse(existing);
    }

    public async Task RenameAsync(string userId, Guid id, string? name)
    {
        var existing = await GetOwnedAsync(userId, id);

        existing.Name = ResolveName(existing, name);
        existing.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(string userId, Guid id)
    {
        var existing = await GetOwnedAsync(userId, id);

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

    public async Task<CvResponse> DuplicateAsync(string userId, Guid id, string language)
    {
        var existing = await GetOwnedAsync(userId, id);

        var copy = new Cv
        {
            UserId = userId,
            Kind = existing.Kind,
            BaseCvId = existing.BaseCvId,
            Name = $"{existing.Name} ({(language == "cs" ? "kopie" : "copy")})",
            Personal = existing.Personal,
            Content = existing.Content,
            TemplateId = existing.TemplateId,
        };
        db.Cv.Add(copy);

        await db.SaveChangesAsync();
        return ToResponse(copy);
    }

    public async Task SetAsBaseAsync(string userId, Guid id)
    {
        var existing = await GetOwnedAsync(userId, id);
        if (existing.Kind == CvKind.Base) throw new ConflictException(ErrorCodes.Cv.AlreadyBase);
        existing.Kind = CvKind.Base;
        existing.BaseCvId = null;

        await db.SaveChangesAsync();
    }

    private async Task<Cv> GetOwnedAsync(string userId, Guid id) =>
        await db.Cv.FirstOrDefaultAsync(cv => cv.Id == id && cv.UserId == userId)
            ?? throw new NotFoundException(ErrorCodes.Cv.NotFound);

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
