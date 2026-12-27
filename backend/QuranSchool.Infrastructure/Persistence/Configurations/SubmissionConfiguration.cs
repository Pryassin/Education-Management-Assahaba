using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuranSchool.Domain.Entities;

namespace QuranSchool.Infrastructure.Persistence.Configurations;

public class SubmissionConfiguration : IEntityTypeConfiguration<Submission>
{
    public void Configure(EntityTypeBuilder<Submission> builder)
    {
        builder.HasIndex(s => new { s.AssignmentId, s.StudentId })
            .IsUnique()
            // Deleted submissions do not count, so a student can submit again.
            .HasFilter("\"IsDeleted\" = false");

        builder.Property(s => s.AnswerTitle).HasMaxLength(200);
    }
}
