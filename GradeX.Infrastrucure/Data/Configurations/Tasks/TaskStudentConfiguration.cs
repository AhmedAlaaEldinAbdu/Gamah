using GradeX.Domain.Entities.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Persistence.Configurations.Tasks
{
    public class TaskStudentConfiguration : IEntityTypeConfiguration<TaskStudent>
    {
        public void Configure(EntityTypeBuilder<TaskStudent> builder)
        {
            // ===============================
            // Table
            // ===============================
            builder.ToTable("TaskStudents");

            // ===============================
            // Key
            // ===============================
            builder.HasKey(ts => ts.Id);

            // ===============================
            // Properties
            // ===============================
            builder.Property(ts => ts.SubmissionStatus)
                   .IsRequired();

            // ===============================
            // Relationships
            // ===============================

            // 🔹 TaskStudent → SchoolTask (Many-to-One)
            builder.HasOne(ts => ts.SchoolTask)
                   .WithMany(st => st.TaskStudents)
                   .HasForeignKey(ts => ts.SchoolTaskId)
                   .OnDelete(DeleteBehavior.Cascade);

            // 🔹 TaskStudent → Student (Many-to-One)
            builder.HasOne(ts => ts.Student)
                   .WithMany(ts=>ts.TaskStudents) // لو عندك Navigation في Student غيرها
                   .HasForeignKey(ts => ts.StudentId)
                   .OnDelete(DeleteBehavior.Restrict);

            // 🔹 TaskStudent → TaskCorrection (One-to-One Optional)
            builder.HasOne(ts => ts.TaskCorrection)
                   .WithOne(tc => tc.TaskStudent)
                   .HasForeignKey<TaskCorrection>(tc => tc.TaskStudentId)
                   .OnDelete(DeleteBehavior.Cascade);

            // 🔹 TaskStudent → Attachments (One-to-Many)
            builder.HasMany(ts => ts.Attachments)
                   .WithOne(a => a.TaskStudent)
                   .HasForeignKey(a => a.TaskStudentId)
                   .OnDelete(DeleteBehavior.Cascade);

            // ===============================
            // Indexes
            // ===============================

            // منع تكرار نفس الطالب لنفس الواجب
            builder.HasIndex(ts => new { ts.SchoolTaskId, ts.StudentId })
                   .IsUnique();
        }
    }
}
