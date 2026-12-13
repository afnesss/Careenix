using Careenix.Data.Entities.Base;
using Careenix.Data.ValueObjects;

namespace Careenix.Data.Entities;

public class VacancyBrief : EntityBase
{
    public Guid VacancyId { get; set; }
    public virtual Vacancy Vacancy { get; set; } = default!;

    public string Language { get; set; } = default!;

    public VacancyBriefContent Content { get; set; } = new();
}
