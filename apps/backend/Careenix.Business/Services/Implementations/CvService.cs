using Careenix.Business.Models;
using Careenix.Data;
using Careenix.Data.Entities;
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
