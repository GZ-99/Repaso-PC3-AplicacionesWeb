using PC212206.U202416903.Clerky.Platform.Shared.Domain.Model.Entities;

namespace PC212206.U202416903.Clerky.Platform.Paperwork.Domain.Model.Aggregate;

public partial class Contract : IAuditableEntity
{
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}
