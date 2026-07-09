using StudyLens.Domain.Common;
using StudyLens.Domain.Enums;

namespace StudyLens.Domain.Entities;

public class Goal : AuditableEntity
{
    public Guid UserId { get; set; }
    public Guid? SubjectId { get; set; }
    public int TargetMinutes { get; set; }
    public int CurrentProgressMinutes { get; set; }
    public GoalPeriod Period { get; set; }
    public GoalStatus Status { get; set; }
    public bool IsArchived { get; set; }
    public DateOnly StartsAt { get; set; }
    public DateOnly EndsAt { get; set; }
    public DateTime? CompletedAt { get; set; }

    // Navigation properties
    public User User { get; set; } = null!;
    public Subject? Subject { get; set; }
}
