using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudyLens.Domain.Entities;

namespace StudyLens.Infrastructure.Persistence.Configurations;

public class SubjectConfiguration : IEntityTypeConfiguration<Subject>
{
    public void Configure(EntityTypeBuilder<Subject> builder)
    {
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(s => s.ColorHex)
            .IsRequired()
            .HasMaxLength(7);

        builder.HasMany(s => s.StudySessions)
            .WithOne(ss => ss.Subject)
            .HasForeignKey(ss => ss.SubjectId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(s => s.Goals)
            .WithOne(g => g.Subject)
            .HasForeignKey(g => g.SubjectId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
