using GradeX.Domain.Entities.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Persistence.Configurations.Tasks
{
    public class TaskSubmissionAttachmentConfiguration
        : IEntityTypeConfiguration<TaskSubmissionAttachment>
    {
        public void Configure(EntityTypeBuilder<TaskSubmissionAttachment> builder)
        {
            // ===============================
            // Table
            // ===============================
            builder.ToTable("TaskSubmissionAttachments");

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
            builder.HasOne(a => a.TaskStudent)
                   .WithMany(ts => ts.Attachments)
                   .HasForeignKey(a => a.TaskStudentId)
                   .OnDelete(DeleteBehavior.Cascade);

            // ===============================
            // Indexes
            // ===============================
            builder.HasIndex(a => a.TaskStudentId);
        }
    }
}
