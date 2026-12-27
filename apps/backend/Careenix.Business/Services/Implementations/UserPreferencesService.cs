using Careenix.Business.Errors;
using Careenix.Business.Exceptions;
using Careenix.Business.Matching;
using Careenix.Business.Models;
using Careenix.Data;
using Careenix.Data.Constants;
using Careenix.Data.Embeddings;
using Careenix.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OpenAI.Embeddings;
using Pgvector;

namespace Careenix.Business.Services.Implementations;

public class UserPreferencesService(
    EmbeddingClient embeddingClient,
    CareenixDbContext db,
    ICurrentUser currentUser,
    ILogger<UserPreferencesService> logger) : IUserPreferencesService
{
    private string UserId => currentUser.UserId;

    private static readonly EmbeddingGenerationOptions Options = new() { Dimensions = EmbeddingText.Dimensions };
    private static readonly string[] VacancyLanguages = ["cs", "en"];

    public async Task<Preferences> GetAsync()
    {
        var preferences = await db.UserPreferences.FirstOrDefaultAsync(p => p.UserId == UserId);

        if (preferences is null)
        {
            return new Preferences();
        }

        return ToModel(preferences);
    }

    public async Task UpsertAsync(Preferences preferences)
    {
        var existing = await db.UserPreferences.FirstOrDefaultAsync(p => p.UserId == UserId);

        if (existing is null)
        {
            existing = new UserPreferences { UserId = UserId };
            db.UserPreferences.Add(existing);
        }
        string oldText = EmbeddingText.ForPreferences(existing);
        ApplyTo(existing, preferences);
        existing.SourceCvId = preferences.SourceCvId is Guid cvId && await db.Cv.AnyAsync(c => c.Id == cvId && c.UserId == UserId)
            ? cvId
            : null;
        string newText = EmbeddingText.ForPreferences(existing);

        if ((existing.Embedding == null && newText != "") || newText != oldText)
        {
            if (newText == "")
            {
                existing.Embedding = null;
            }
            else
            {
                try
                {
                    OpenAIEmbedding embedding = await embeddingClient.GenerateEmbeddingAsync(newText, Options);
                    existing.Embedding = new Vector(embedding.ToFloats());
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Embedding failed for user {UserId}", UserId);
                    existing.Embedding = null;
                }
            }
        }

        await db.SaveChangesAsync();
    }

    public async Task<PreferencesFromCv> FillFromCv(Guid cvId)
    {
        var cv = await db.Cv.FirstOrDefaultAsync(cv => cv.Id == cvId && cv.UserId == UserId);

        if (cv is null)
        {
            throw new NotFoundException(ErrorCodes.Cv.NotFound);
        }

        var personal = cv.Personal;
        var content = cv.Content;

        bool rolesSearchable = VacancyLanguages.Contains(content.Language?.ToLowerInvariant());
        var currentRoles = content.Experience.Where(e => e.IsCurrent).Select(e => e.Title);
        var roles = !rolesSearchable ? []
            : currentRoles.Any() ? currentRoles
            : content.Experience.Take(1).Select(e => e.Title); // kdyz neni tak vzit z prvni zkusenosti

        var technologies = content.Experience.SelectMany(e => e.Technologies)
            .Concat(content.Projects.SelectMany(p => p.Technologies)); //spojuje do jednoho array, cisteni duplicates uz dela canonical

        return new PreferencesFromCv
        {
            DesiredRoles = [.. roles.Select(r => r.Trim()).Where(r => r.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase)],
            CountryCode = string.IsNullOrWhiteSpace(personal.CountryCode) ? [] : [personal.CountryCode],
            City = string.IsNullOrWhiteSpace(personal.City) ? [] : CityNames.ToCanonical([personal.City]),
            Seniority = TitleKeywordExtractor.ApplySeniority(content.Headline ?? string.Empty, []),
            Technologies = TechnologyNames.ToCanonical(technologies),
            Language = [.. content.Languages
                .Where(l => !string.IsNullOrWhiteSpace(l.Code))
                .Select(l => l.Level is null ? l.Code.ToLowerInvariant() : $"{l.Code.ToLowerInvariant()}-{l.Level}")
                .Distinct()],
            Education = EducationLevels.Highest(content.Education.Where(e => !e.IsCurrent).Select(e => e.Level)),
        };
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
        ExcludedSources = entity.ExcludedSources,
        SourceCvId = entity.SourceCvId
    };

    private static void ApplyTo(UserPreferences entity, Preferences model)
    {
        entity.DesiredRoles = model.DesiredRoles;
        entity.CountryCode = model.CountryCode;
        entity.City = CityNames.ToCanonical(model.City);
        entity.Seniority = model.Seniority;
        entity.EmploymentType = model.EmploymentType;
        entity.RemoteType = model.RemoteType;
        entity.Technologies = TechnologyNames.ToCanonical(model.Technologies);
        entity.IndustryGroup = model.IndustryGroup;
        entity.Language = model.Language;
        entity.Education = model.Education;
        entity.SalaryMin = model.SalaryMin;
        entity.Currency = model.Currency;
        entity.ExcludedSources = model.ExcludedSources;
    }
}