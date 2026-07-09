using StudyLens.Domain.Common;

namespace StudyLens.Domain.Entities;

public class UserSettings : AuditableEntity
{
    public Guid UserId { get; set; }
    public string Theme { get; set; } = "system";
    public string Language { get; set; } = "tr";
    public string Timezone { get; set; } = "Europe/Istanbul";
    public bool NotificationsEnabled { get; set; } = true;
    public bool GoalReminderEnabled { get; set; } = true;
    public int PomodoroWorkMinutes { get; set; } = 25;
    public int PomodoroBreakMinutes { get; set; } = 5;
    public int PomodoroLongBreakMinutes { get; set; } = 15;
    public int PomodoroRoundsBeforeLongBreak { get; set; } = 4;

    // Navigation properties
    public User User { get; set; } = null!;
}
