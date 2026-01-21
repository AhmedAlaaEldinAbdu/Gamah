using GradeX.Domain.Entities.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Persistence.Configurations.Tasks
{
    public class TaskCorrectionConfiguration : IEntityTypeConfiguration<TaskCorrection>
    {
        public void Configure(EntityTypeBuilder<TaskCorrection> builder)
        {
            // ===============================
            // Table
            // ===============================
            builder.ToTable("TaskCorrections");

            // ===============================
            // Key
            // ===============================
            builder.HasKey(tc => tc.Id);

            // ===============================
            // Properties
            // ===============================

            builder.Property(tc => tc.CorrectionType)
                   .IsRequired();

            builder.Property(tc => tc.StudentScore)
                   .HasPrecision(5, 2); // مثال: 99.50

            builder.Property(tc => tc.MaxScore)
                   .HasPrecision(5, 2);

            builder.Property(tc => tc.Feedback)
                   .HasMaxLength(2000);

            // ===============================
            // Relationships
            // ===============================

            // 🔹 TaskCorrection → TaskStudent (One-to-One Required)
            builder.HasOne(tc => tc.TaskStudent)
                   .WithOne(ts => ts.TaskCorrection)
                   .HasForeignKey<TaskCorrection>(tc => tc.TaskStudentId)
                   .OnDelete(DeleteBehavior.Cascade);

            // 🔹 TaskCorrection → Attachments (One-to-Many)
            builder.HasMany(tc => tc.Attachments)
                   .WithOne(a => a.TaskCorrection)
                   .HasForeignKey(a => a.TaskCorrectionId)
                   .OnDelete(DeleteBehavior.Cascade);

            // ===============================
            // Indexes
            // ===============================

            // ضمان One-to-One فعليًا
            builder.HasIndex(tc => tc.TaskStudentId)
                   .IsUnique();
        }
    }
}
