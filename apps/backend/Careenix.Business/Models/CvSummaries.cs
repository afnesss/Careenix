namespace Careenix.Business.Models;

public record BaseCvSummary(
    Guid Id,
    string? Name,
    DateTime CreatedAt,
    DateTime LastModifiedAt,
    int OptimizedCount);

public record OptimizedCvSummary(
    Guid Id,
    string? Name,
    Guid? VacancyId,
    string? VacancyTitle,
    string? Company,
    int? MatchPercent,
    CvReference? BaseCv,
    DateTime LastModifiedAt);

public record CvReference(Guid Id, string? Name, DateTime CreatedAt);
