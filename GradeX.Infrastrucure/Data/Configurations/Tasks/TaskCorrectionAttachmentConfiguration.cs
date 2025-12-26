using GradeX.Domain.Entities.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Persistence.Configurations.Tasks
{
    public class TaskCorrectionAttachmentConfiguration
        : IEntityTypeConfiguration<TaskCorrectionAttachment>
    {
        public void Configure(EntityTypeBuilder<TaskCorrectionAttachment> builder)
        {
            // ===============================
            // Table
            // ===============================
            builder.ToTable("TaskCorrectionAttachments");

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
            builder.HasOne(a => a.TaskCorrection)
                   .WithMany(tc => tc.Attachments)
                   .HasForeignKey(a => a.TaskCorrectionId)
                   .OnDelete(DeleteBehavior.Cascade);

            // ===============================
            // Indexes
            // ===============================
            builder.HasIndex(a => a.TaskCorrectionId);
        }
    }
}
