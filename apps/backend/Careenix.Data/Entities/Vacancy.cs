using Careenix.Data.Entities.Base;
using Careenix.Data.ValueObjects;
using NpgsqlTypes;
using Pgvector;

namespace Careenix.Data.Entities;

public class Vacancy : EntityBase, IAuditable
{
    public required string SourceKey { get; set; }

    public virtual VacancySource Source { get; set; } = default!;

    public required string ExternalId { get; set; }

    public required string ExternalUrl { get; set; }

    public required string DedupHash { get; set; }

    public required string Title { get; set; }

    public string? Company { get; set; }

    public string? CompanyExternalId { get; set; }

    public string? CompanyWebsiteUrl { get; set; }

    public string? CompanyLogoUrl { get; set; }

    public ICollection<DescriptionBlock> DescriptionBlocks { get; set; } = [];

    public string DescriptionText { get; set; } = default!;

    public string[] Category { get; set; } = [];

    public string[] IndustryGroup { get; set; } = [];

    public string[] CountryCode { get; set; } = [];

    public string[] City { get; set; } = [];

    public string? LocationRaw { get; set; }

    public string[] Seniority { get; set; } = [];

    public string[] EmploymentType { get; set; } = [];

    public string[] RemoteType { get; set; } = [];

    public string[] Technologies { get; set; } = [];

    public decimal? SalaryMin { get; set; }

    public decimal? SalaryMax { get; set; }

    public string? Currency { get; set; }

    public string? SalaryUnit { get; set; }

    public string[] Language { get; set; } = [];

    public string? Education { get; set; }

    public string OriginalLanguage { get; set; } = default!;

    public DateTime? PostedAt { get; set; }

    public bool IsActive { get; set; }

    public DateTime? DetailFetchedAt { get; set; }

    public DateTime? EnrichedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public NpgsqlTsVector SearchVector { get; set; } = default!;

    public Vector? Embedding { get; set; }
}
