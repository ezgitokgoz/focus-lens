using Microsoft.EntityFrameworkCore;
using StudyLens.Domain.Entities;

namespace StudyLens.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Subject> Subjects => Set<Subject>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<StudySession> StudySessions => Set<StudySession>();
    public DbSet<Goal> Goals => Set<Goal>();
    public DbSet<UserSettings> UserSettings => Set<UserSettings>();
    public DbSet<SessionTag> SessionTags => Set<SessionTag>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Entity configurations are registered here automatically when added.
        // Uses the IEntityTypeConfiguration<T> pattern — each entity gets
        // its own configuration class inside Persistence/Configurations/.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // Default column type for all string properties — prevents nvarchar(max).
        configurationBuilder.Properties<string>().HaveMaxLength(500);

        base.ConfigureConventions(configurationBuilder);
    }
}
