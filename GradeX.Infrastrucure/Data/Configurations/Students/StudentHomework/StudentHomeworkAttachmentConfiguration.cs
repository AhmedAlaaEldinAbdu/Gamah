

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Students.StudentHomework
{
    public class StudentHomeworkAttachmentConfiguration : IEntityTypeConfiguration<Domain.Entities.Students.StudentHomework.StudentHomeworkAttachment>
    {
        public void Configure(EntityTypeBuilder<Domain.Entities.Students.StudentHomework.StudentHomeworkAttachment> builder)
        {
            // Table Name
            builder.ToTable("StudentHomeworkAttachments");

            // Primary Key
            builder.HasKey(x => x.Id);

            // =========================
            // Relationships
            // =========================

            // Student
            builder.HasOne(x => x.StudentHomework)
                   .WithMany(x => x.Attachments)
                   .HasForeignKey(x => x.StudentHomeworkId)
                   .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
