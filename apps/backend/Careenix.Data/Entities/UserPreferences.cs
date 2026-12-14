using Careenix.Data.Entities.Base;
using Pgvector;

namespace Careenix.Data.Entities;

public class UserPreferences : EntityBase, IAuditable
{
    public string UserId { get; set; } = default!;
    public virtual AppUser User { get; set; } = default!;

    public string[] DesiredRoles { get; set; } = [];

    public string[] CountryCode { get; set; } = [];
    public string[] City { get; set; } = [];
    public string[] Seniority { get; set; } = [];
    public string[] EmploymentType { get; set; } = [];
    public string[] RemoteType { get; set; } = [];
    public string[] Technologies { get; set; } = [];
    public string[] IndustryGroup { get; set; } = [];
    public string[] Language { get; set; } = [];
    public string? Education { get; set; }
    public decimal? SalaryMin { get; set; }
    public string? Currency { get; set; }

    public string[] ExcludedSources { get; set; } = [];

    public Guid? SourceCvId { get; set; }
    public virtual Cv? SourceCv { get; set; }

    public Vector? Embedding { get; set; }

    public DateTime? UpdatedAt { get; set; }
}