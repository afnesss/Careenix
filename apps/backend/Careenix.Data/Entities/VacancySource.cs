using Careenix.Data.Enums;

namespace Careenix.Data.Entities;

public class VacancySource
{
    public int Id { get; set; }

    public required string Key { get; set; }

    public required string Name { get; set; }

    public string? BaseUrl { get; set; }

    public string? LogoUrl { get; set; }

    public SourceType Type { get; set; }

    public bool IsEnabled { get; set; }

    public DateTime? LastRunAt { get; set; }

    public DateTime? LastSuccessAt { get; set; }

    public int? LastItemsCount { get; set; }

    public string? LastError { get; set; }

    public ICollection<Vacancy> Vacancies { get; set; } = [];
}
