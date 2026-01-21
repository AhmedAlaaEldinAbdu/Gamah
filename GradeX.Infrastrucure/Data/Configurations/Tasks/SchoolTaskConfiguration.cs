using GradeX.Domain.Entities.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Persistence.Configurations.Tasks
{
    public class SchoolTaskConfiguration : IEntityTypeConfiguration<SchoolTask>
    {
        public void Configure(EntityTypeBuilder<SchoolTask> builder)
        {
            // ========================
            // Table
            // ========================
            builder.ToTable("SchoolTasks");

            // ========================
            // Key
            // ========================
            builder.HasKey(t => t.Id);

            // ========================
            // Properties
            // ========================
            builder.Property(t => t.NameAr)
                   .IsRequired()
                   .HasMaxLength(250);

            builder.Property(t => t.NameEn)
                   .IsRequired()
                   .HasMaxLength(250);

            builder.Property(t => t.TaskType)
                   .IsRequired();

            builder.Property(t => t.AssignmentType)
                   .IsRequired();

            builder.Property(t => t.Date)
                   .IsRequired();

            builder.Property(t => t.DeliveryDate)
                   .IsRequired();

            builder.Property(t => t.StartPageNumber)
                   .IsRequired(false);

            builder.Property(t => t.EndPageNumber)
                   .IsRequired(false);

            builder.Property(t => t.DescriptionAr)
                   .HasMaxLength(1000)
                   .IsRequired(false);

            builder.Property(t => t.DescriptionEn)
                   .HasMaxLength(1000)
                   .IsRequired(false);

            // ========================
            // Relationships
            // ========================

            builder.HasOne(t => t.LKSchoolStage)
                   .WithMany(ts => ts.SchoolTasks)
                   .HasForeignKey(t => t.LKSchoolStageId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(t => t.SchoolBranches)
                   .WithMany(ts => ts.SchoolTasks)
                   .HasForeignKey(t => t.SchoolBranchesId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(t => t.Classroom)
                   .WithMany(ts => ts.SchoolTasks)
                   .HasForeignKey(t => t.ClassroomId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(t => t.Material)
                   .WithMany(ts => ts.SchoolTasks)
                   .HasForeignKey(t => t.MaterialId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(t => t.TaskStudents)
                   .WithOne(ts => ts.SchoolTask)
                   .HasForeignKey(ts => ts.SchoolTaskId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(t => t.Attachments)
                   .WithOne(a => a.SchoolTask)
                   .HasForeignKey(a => a.SchoolTaskId)
                   .OnDelete(DeleteBehavior.Cascade);

            // ========================
            // Indexes
            // ========================
            builder.HasIndex(t => new { t.ClassroomId, t.MaterialId });
        }
    }
}
