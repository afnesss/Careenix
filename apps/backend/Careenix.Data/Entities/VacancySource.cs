using System.ComponentModel.DataAnnotations;

namespace Careenix.Data.Entities
{
    public class VacancySource
    {
        public int Id { get; set; }

        [MaxLength(50)]
        public required string Key { get; set; }

        [MaxLength(100)]
        public required string Name { get; set; }

        [MaxLength(300)]
        public string? BaseUrl { get; set; }

        [MaxLength(300)]
        public string? LogoUrl { get; set; }

        public SourceType Type { get; set; } = SourceType.Bulk;

        public bool IsEnabled { get; set; } = true;

        public DateTime? LastRunAt { get; set; }

        public DateTime? LastSuccessAt { get; set; }

        public int? LastItemsCount { get; set; }

        public string? LastError { get; set; }

        public ICollection<Vacancy> Vacancies { get; set; } = [];
    }
}
