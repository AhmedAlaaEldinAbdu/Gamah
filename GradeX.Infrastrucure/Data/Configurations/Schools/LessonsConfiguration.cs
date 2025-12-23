using GradeX.Domain.Entities.School.Lesson;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Persistence.Configurations.School.WeeklySchedule
{
    public class LessonsConfiguration : IEntityTypeConfiguration<Lessons>
    {
        public void Configure(EntityTypeBuilder<Lessons> builder)
        {
            builder.ToTable("Lessons");

            builder.HasKey(w => w.Id);

            builder.Property(w => w.ClassworkFromPage);
            builder.Property(w => w.ClassworkToPage);
            builder.Property(w => w.HomeworkFromPage);
            builder.Property(w => w.HomeworkToPage);

            builder.Property(w => w.HomeworkDescriptionAr)
                .HasMaxLength(1000);

            builder.Property(w => w.HomeworkDescriptionEn)
                .HasMaxLength(1000);

            builder.Property(w => w.IsHomeworkForAllStudents)
                .HasDefaultValue(false);

            // Relationships
            builder.HasOne(w => w.Material)
                .WithMany(w => w.Lessons)
                .HasForeignKey(w => w.MaterialId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(w => w.Teacher)
                .WithMany(w => w.Lessons)
                .HasForeignKey(w => w.TeacherId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(w => w.Book)
                .WithMany(w => w.Lessons)
                .HasForeignKey(w => w.BookId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(w => w.SchoolBranches)
                .WithMany(w => w.Lessons)
                .HasForeignKey(w => w.SchoolBranchesId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(w => w.LessonsStudent)
                .WithOne(s => s.Lessons)
                .HasForeignKey(s => s.LessonsId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(w => w.Attachments)
                .WithOne(a => a.Lessons)
                .HasForeignKey(a => a.LessonsId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(w => w.LKSchoolStage)
               .WithMany(w => w.Lessons)
               .HasForeignKey(w => w.LKSchoolStageId)
               .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(w => w.Classroom)
               .WithMany(w => w.Lessons)
               .HasForeignKey(w => w.ClassroomId)
               .OnDelete(DeleteBehavior.SetNull);
        }
    }
}