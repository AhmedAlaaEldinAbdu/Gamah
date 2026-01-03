
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Students.StudentReminder
{
    public class StudentReminderComfiguration : IEntityTypeConfiguration<Domain.Entities.Students.StudentReminder.StudentReminder>
    {
        public void Configure(EntityTypeBuilder<Domain.Entities.Students.StudentReminder.StudentReminder> builder)
        {
            // Table Name
            builder.ToTable("StudentReminders");

            // Primary Key
            builder.HasKey(x => x.Id);

            // =========================
            // Relationships
            // =========================

            // Student
            builder.HasOne(x => x.Student)
                   .WithMany(x => x.StudentReminders)
                   .HasForeignKey(x => x.StudentId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.SchoolBranches)
                  .WithMany(x => x.StudentReminders)
                  .HasForeignKey(x => x.SchoolBrancheId)
                  .OnDelete(DeleteBehavior.SetNull);

        }
    }
}
