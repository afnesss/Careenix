using Careenix.Business.Errors;
using Careenix.Business.Exceptions;
using Careenix.Business.Models;
using Careenix.Data;
using Careenix.Data.Entities;
using Careenix.Data.Enums;
using Microsoft.EntityFrameworkCore;

namespace Careenix.Business.Services.Implementations;

public sealed class CvService(CareenixDbContext db, ICurrentUser currentUser) : ICvService
{
    private string UserId => currentUser.UserId;


    public async Task<CvResponse> GetAsync(Guid id)
    {
        var cv = await GetOwnedAsync(id);
        return ToResponse(cv);
    }

    public async Task<CvResponse> CreateAsync(CvModel cvModel)
    {
        var cv = new Cv { Id = Guid.CreateVersion7(), UserId = UserId, Kind = CvKind.Base };
        ApplyTo(cv, cvModel);
        db.Cv.Add(cv);

        await db.SaveChangesAsync();
        return ToResponse(cv);
    }

    public async Task<CvResponse> UpdateAsync(Guid id, CvModel cvModel)
    {
        var existing = await GetOwnedAsync(id);

        existing.UpdatedAt = DateTime.UtcNow;
        ApplyTo(existing, cvModel);

        await db.SaveChangesAsync();
        return ToResponse(existing);
    }

    public async Task RenameAsync(Guid id, string? name)
    {
        var existing = await GetOwnedAsync(id);

        existing.Name = ResolveName(existing, name);
        existing.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var existing = await GetOwnedAsync(id);

        db.Cv.Remove(existing);
        await db.SaveChangesAsync();
    }

    public async Task<BaseCvSummary[]> GetBaseListAsync()
    {
        return await db.Cv
            .Where(cv => cv.UserId == UserId && cv.Kind == CvKind.Base)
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

    public async Task<OptimizedCvSummary[]> GetOptimizedListAsync()
    {
        return await db.Cv
            .Where(cv => cv.UserId == UserId && cv.Kind == CvKind.Optimized)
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

    public async Task<CvResponse> DuplicateAsync(Guid id, string language)
    {
        var existing = await GetOwnedAsync(id);

        var copy = new Cv
        {
            UserId = UserId,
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

    public async Task<CvResponse> OptimizeAsync(Guid id, Guid vacancyId, int matchPercent, CvModel cvModel)
    {
        var source = await GetOwnedAsync(id);
        var vacancy = await db.Vacancies.FirstOrDefaultAsync(v => v.Id == vacancyId) ?? throw new NotFoundException(ErrorCodes.Vacancy.NotFound);

        var copy = new Cv
        {
            Id = Guid.CreateVersion7(),
            UserId = UserId,
            Kind = CvKind.Optimized,
            BaseCvId = source.Kind == CvKind.Base ? source.Id : source.BaseCvId,
            VacancyId = vacancy.Id,
            MatchPercent = Math.Clamp(matchPercent, 0, 100),
        };
        ApplyTo(copy, cvModel);
        db.Cv.Add(copy);

        await db.SaveChangesAsync();
        return ToResponse(copy);
    }

    public async Task SetAsBaseAsync(Guid id)
    {
        var existing = await GetOwnedAsync(id);
        if (existing.Kind == CvKind.Base) throw new ConflictException(ErrorCodes.Cv.AlreadyBase);
        existing.Kind = CvKind.Base;
        existing.BaseCvId = null;

        await db.SaveChangesAsync();
    }

    private async Task<Cv> GetOwnedAsync(Guid id) =>
        await db.Cv.FirstOrDefaultAsync(cv => cv.Id == id && cv.UserId == UserId)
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
