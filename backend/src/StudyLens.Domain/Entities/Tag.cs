using StudyLens.Domain.Common;

namespace StudyLens.Domain.Entities;

public class Tag : AuditableEntity
{
    public Guid UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ColorHex { get; set; } = string.Empty;

    // Navigation properties
    public User User { get; set; } = null!;
    public ICollection<SessionTag> SessionTags { get; set; } = [];
}
