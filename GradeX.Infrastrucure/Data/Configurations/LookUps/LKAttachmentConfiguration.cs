using GradeX.Domain.Entities.LookUps;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.LookUps
{
    public class LKAttachmentConfiguration
        : IEntityTypeConfiguration<LKAttachment>
    {
        public void Configure(EntityTypeBuilder<LKAttachment> builder)
        {
            // Table
            builder.ToTable("LKAttachments");

            // Key
            builder.HasKey(x => x.Id);

            // Properties
            builder.Property(x => x.Url)
                   .IsRequired()
                   .HasMaxLength(500);

            builder.Property(x => x.Background)
                   .HasMaxLength(1000);

            // Index (اختياري لتحسين الأداء)
            builder.HasIndex(x => x.Url);

            // Relationship: One Attachment -> Many Users
            builder.HasMany(x => x.ApplicationUsers)
                   .WithOne(u => u.LKAttachment)
                   .HasForeignKey(u => u.LKAttachmentId)
                   .OnDelete(DeleteBehavior.SetNull);
        }
    }
}