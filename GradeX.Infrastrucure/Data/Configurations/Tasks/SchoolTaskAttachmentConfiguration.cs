using GradeX.Domain.Entities.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Persistence.Configurations.Tasks
{
    public class SchoolTaskAttachmentConfiguration
        : IEntityTypeConfiguration<SchoolTaskAttachment>
    {
        public void Configure(EntityTypeBuilder<SchoolTaskAttachment> builder)
        {
            // ===============================
            // Table
            // ===============================
            builder.ToTable("SchoolTaskAttachments");

            // ===============================
            // Key
            // ===============================
            builder.HasKey(a => a.Id);

            // ===============================
            // Properties
            // ===============================
            builder.Property(a => a.FileUrl)
                   .IsRequired()
                   .HasMaxLength(500);

            // ===============================
            // Relationships
            // ===============================
            builder.HasOne(a => a.SchoolTask)
                   .WithMany(t => t.Attachments)
                   .HasForeignKey(a => a.SchoolTaskId)
                   .OnDelete(DeleteBehavior.Cascade);

            // ===============================
            // Indexes
            // ===============================
            builder.HasIndex(a => a.SchoolTaskId);
        }
    }
}
