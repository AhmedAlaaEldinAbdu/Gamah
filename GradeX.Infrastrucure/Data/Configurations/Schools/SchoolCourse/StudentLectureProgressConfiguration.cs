

using GradeX.Domain.Entities.School.SchoolCourse;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Schools.TrainingCourse
{
    public class StudentLectureProgressConfiguration
        : IEntityTypeConfiguration<StudentLectureProgress>
    {
        public void Configure(EntityTypeBuilder<StudentLectureProgress> builder)
        {
            builder.ToTable("StudentLectureProgresses");

            builder.HasKey(la => la.Id);

            builder.HasOne(x => x.Student)
                .WithMany()
                .HasForeignKey(x => x.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.SchoolLecture)
                .WithMany(x => x.StudentProgresses)
                .HasForeignKey(x => x.SchoolLectureId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
