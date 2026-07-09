using StudyLens.Domain.Common;

namespace StudyLens.Domain.Entities;

public class SessionTag : BaseEntity
{
    public Guid SessionId { get; set; }
    public Guid TagId { get; set; }

    // Navigation properties
    public StudySession Session { get; set; } = null!;
    public Tag Tag { get; set; } = null!;
}
