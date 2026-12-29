using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuranSchool.Domain.Entities;

namespace QuranSchool.Infrastructure.Persistence.Configurations;

public class NewsItemConfiguration : IEntityTypeConfiguration<NewsItem>
{
    public void Configure(EntityTypeBuilder<NewsItem> builder)
    {
        builder.Property(n => n.Title).HasMaxLength(200);

        builder.HasOne(n => n.Image)
            .WithMany()
            .HasForeignKey(n => n.ImageId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
