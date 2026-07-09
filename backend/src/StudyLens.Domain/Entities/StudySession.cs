using StudyLens.Domain.Common;
using StudyLens.Domain.Enums;

namespace StudyLens.Domain.Entities;

public class StudySession : AuditableEntity
{
    public Guid UserId { get; set; }
    public Guid? SubjectId { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime StartedAt { get; set; }
    public DateTime? EndedAt { get; set; }
    public int DurationMinutes { get; set; }
    public SessionStatus Status { get; set; }
    public SessionType SessionType { get; set; }
    public int? Mood { get; set; }
    public int? FocusLevel { get; set; }
    public int? EnergyLevel { get; set; }
    public string? Reflection { get; set; }

    // Navigation properties
    public User User { get; set; } = null!;
    public Subject? Subject { get; set; }
    public ICollection<SessionTag> SessionTags { get; set; } = [];
}
