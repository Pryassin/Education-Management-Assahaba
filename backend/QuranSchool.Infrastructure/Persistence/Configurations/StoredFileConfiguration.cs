using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuranSchool.Domain.Entities;

namespace QuranSchool.Infrastructure.Persistence.Configurations;

public class StoredFileConfiguration : IEntityTypeConfiguration<StoredFile>
{
    public void Configure(EntityTypeBuilder<StoredFile> builder)
    {
        builder.Property(f => f.FileName).HasMaxLength(StoredFile.MaxFileNameLength);
        builder.Property(f => f.ContentType).HasMaxLength(100);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(f => f.OwnerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(f => f.Submission)
            .WithMany(s => s.Files)
            .HasForeignKey(f => f.SubmissionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(f => f.Assignment)
            .WithMany(a => a.Files)
            .HasForeignKey(f => f.AssignmentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
