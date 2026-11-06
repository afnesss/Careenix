using Careenix.Data.Entities.Base;
using Careenix.Data.Enums;
using Careenix.Data.ValueObjects;

namespace Careenix.Data.Entities;

public class Cv : EntityBase, IAuditable
{
    public string UserId { get; set; } = default!;
    public virtual AppUser User { get; set; } = default!;

    public CvKind Kind { get; set; }

    public string? Name { get; set; }

    public Guid? BaseCvId { get; set; }
    public virtual Cv? BaseCv { get; set; }
    public virtual ICollection<Cv> OptimizedCvs { get; set; } = [];

    public Guid? VacancyId { get; set; }
    public virtual Vacancy? Vacancy { get; set; }

    public int? MatchPercent { get; set; }

    public CvPersonal Personal { get; set; } = new();
    public CvContent Content { get; set; } = new();

    public string TemplateId { get; set; } = default!;

    public DateTime? UpdatedAt { get; set; }
}
