using Careenix.Business.Models;
using Careenix.Data;
using Careenix.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Careenix.Business.Services.Implementations;

public class UserPreferencesService(CareenixDbContext db) : IUserPreferencesService
{
    public async Task<Preferences> GetAsync(string userId)
    {
        var preferences = await db.UserPreferences.FirstOrDefaultAsync(p => p.UserId == userId);

        if (preferences is null)
        {
            return new Preferences();
        }

        return ToModel(preferences);
    }

    public async Task UpsertAsync(string userId, Preferences preferences)
    {
        var existing = await db.UserPreferences.FirstOrDefaultAsync(p => p.UserId == userId);

        if (existing is null)
        {
            existing = new UserPreferences { UserId = userId };
            db.UserPreferences.Add(existing);
        }
        ApplyTo(existing, preferences);

        await db.SaveChangesAsync();
    }

    private static Preferences ToModel(UserPreferences entity) => new()
    {
        DesiredRoles = entity.DesiredRoles,
        CountryCode = entity.CountryCode,
        City = entity.City,
        Seniority = entity.Seniority,
        EmploymentType = entity.EmploymentType,
        RemoteType = entity.RemoteType,
        Technologies = entity.Technologies,
        IndustryGroup = entity.IndustryGroup,
        Language = entity.Language,
        Education = entity.Education,
        SalaryMin = entity.SalaryMin,
        Currency = entity.Currency,
        ExcludedSources = entity.ExcludedSources
    };

    private static void ApplyTo(UserPreferences entity, Preferences model)
    {
        entity.DesiredRoles = model.DesiredRoles;
        entity.CountryCode = model.CountryCode;
        entity.City = model.City;
        entity.Seniority = model.Seniority;
        entity.EmploymentType = model.EmploymentType;
        entity.RemoteType = model.RemoteType;
        entity.Technologies = model.Technologies;
        entity.IndustryGroup = model.IndustryGroup;
        entity.Language = model.Language;
        entity.Education = model.Education;
        entity.SalaryMin = model.SalaryMin;
        entity.Currency = model.Currency;
        entity.ExcludedSources = model.ExcludedSources;
    }
}