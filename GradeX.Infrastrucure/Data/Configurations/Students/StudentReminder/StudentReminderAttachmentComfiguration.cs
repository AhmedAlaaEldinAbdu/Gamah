

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Students.StudentReminder
{
    public class StudentReminderAttachmentComfiguration : IEntityTypeConfiguration<Domain.Entities.Students.StudentReminder.StudentReminderAttachment>
    {
        public void Configure(EntityTypeBuilder<Domain.Entities.Students.StudentReminder.StudentReminderAttachment> builder)
        {
            // Table Name
            builder.ToTable("StudentReminderAttachments");

            // Primary Key
            builder.HasKey(x => x.Id);

            // =========================
            // Relationships
            // =========================

            // Student
            builder.HasOne(x => x.StudentReminder)
                   .WithMany(x => x.Attachments)
                   .HasForeignKey(x => x.StudentReminderId)
                   .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
