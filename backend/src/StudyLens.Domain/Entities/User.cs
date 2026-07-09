using StudyLens.Domain.Common;

namespace StudyLens.Domain.Entities;

public class User : AuditableEntity
{
    public string DisplayName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiry { get; set; }
    public bool IsEmailVerified { get; set; }
    public DateTime? LastLoginAt { get; set; }

    // Navigation properties
    public ICollection<StudySession> StudySessions { get; set; } = [];
    public ICollection<Subject> Subjects { get; set; } = [];
    public ICollection<Tag> Tags { get; set; } = [];
    public ICollection<Goal> Goals { get; set; } = [];
    public UserSettings? Settings { get; set; }
}
