using Careenix.Data.ValueObjects;

namespace Careenix.Business.Models;

public record BaseCvSummary(
    Guid Id,
    string? Name,
    DateTime CreatedAt,
    DateTime LastModifiedAt,
    int OptimizedCount,
    CvPersonal Personal,
    CvContent Content,
    string TemplateId);

public record OptimizedCvSummary(
    Guid Id,
    string? Name,
    Guid? VacancyId,
    string? VacancyTitle,
    string? Company,
    int? MatchPercent,
    CvReference? BaseCv,
    DateTime LastModifiedAt,
    CvPersonal Personal,
    CvContent Content,
    string TemplateId);

public record CvReference(Guid Id, string? Name, DateTime CreatedAt);
