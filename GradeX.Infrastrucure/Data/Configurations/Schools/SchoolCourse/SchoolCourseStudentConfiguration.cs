
using GradeX.Domain.Entities.School.SchoolCourse;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Schools.SchoolCourse
{
    public class SchoolCourseStudentConfiguration
        : IEntityTypeConfiguration<SchoolCourseStudent>
    {
        public void Configure(EntityTypeBuilder<SchoolCourseStudent> builder)
        {
            builder.ToTable("SchoolCourseStudents");

            builder.HasKey(la => la.Id);


            builder.HasOne(x => x.SchoolCourse)
                .WithMany(x => x.CourseStudents)
                .HasForeignKey(x => x.SchoolCourseId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Student)
                .WithMany()
                .HasForeignKey(x => x.StudentId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
