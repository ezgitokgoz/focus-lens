using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudyLens.Domain.Entities;

namespace StudyLens.Infrastructure.Persistence.Configurations;

public class StudySessionConfiguration : IEntityTypeConfiguration<StudySession>
{
    public void Configure(EntityTypeBuilder<StudySession> builder)
    {
        builder.HasKey(ss => ss.Id);

        builder.Property(ss => ss.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(ss => ss.DurationMinutes)
            .HasDefaultValue(0);
    }
}
