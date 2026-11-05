using Careenix.Data.Entities.Base;
using Careenix.Data.ValueObjects;

namespace Careenix.Data.Entities;

public class Cv : EntityBase, IAuditable
{
    public string UserId { get; set; } = default!;
    public virtual AppUser User { get; set; } = default!;

    public CvPersonal Personal { get; set; } = new();
    public CvContent Content { get; set; } = new();

    public string TemplateId { get; set; } = default!;

    public DateTime? UpdatedAt { get; set; }
}
