using System.ComponentModel.DataAnnotations;
using NpgsqlTypes;

namespace Careenix.Data.Entities
{
    public class Vacancy
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [MaxLength(50)]
        public required string SourceKey { get; set; }

        public virtual VacancySource Source { get; set; } = default!;

        [MaxLength(500)]
        public required string ExternalId { get; set; }

        [MaxLength(500)]
        public required string ExternalUrl { get; set; }

        [MaxLength(64)]
        public required string DedupHash { get; set; }

        [MaxLength(300)]
        public required string Title { get; set; }

        [MaxLength(200)]
        public string? Company { get; set; }

        [MaxLength(500)]
        public string? CompanyWebsiteUrl { get; set; }

        [MaxLength(500)]
        public string? CompanyLogoUrl { get; set; }

        public ICollection<DescriptionBlock> DescriptionBlocks { get; set; } = [];

        public string DescriptionText { get; set; } = default!;

        [MaxLength(100)]
        public string[] Category { get; set; } = [];

        [MaxLength(2)]
        public string? CountryCode { get; set; }

        [MaxLength(100)]
        public string? City { get; set; }

        [MaxLength(300)]
        public string? LocationRaw { get; set; }

        public string[] Seniority { get; set; } = [];

        public string[] EmploymentType { get; set; } = [];

        public string[] RemoteType { get; set; } = [];

        public string[] Technologies { get; set; } = [];

        public int? SalaryMin { get; set; }

        public int? SalaryMax { get; set; }

        [MaxLength(3)]
        public string? Currency { get; set; }

        [MaxLength(10)]
        public string? SalaryUnit { get; set; }

        [MaxLength(10)]
        public string? Language { get; set; }

        public DateTime PostedAt { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime? DetailFetchedAt { get; set; }

        public DateTime? EnrichedAt { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public NpgsqlTsVector SearchVector { get; set; } = null!;
    }
}
