using StudyLens.Domain.Common;

namespace StudyLens.Domain.Entities;

public class Subject : AuditableEntity
{
    public Guid UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ColorHex { get; set; } = string.Empty;
    public string? Icon { get; set; }

    // Navigation properties
    public User User { get; set; } = null!;
    public ICollection<StudySession> StudySessions { get; set; } = [];
    public ICollection<Goal> Goals { get; set; } = [];
}
