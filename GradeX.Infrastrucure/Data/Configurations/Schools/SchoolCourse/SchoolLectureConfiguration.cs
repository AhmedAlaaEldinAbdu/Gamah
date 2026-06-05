using GradeX.Domain.Entities.School.SchoolCourse;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace GradeX.Infrastructure.Data.Configurations.Schools.TrainingCourse
{
    public class SchoolLectureConfiguration
        : IEntityTypeConfiguration<SchoolLecture>
    {
        public void Configure(EntityTypeBuilder<SchoolLecture> builder)
        {
            builder.ToTable("SchoolLectures");

            builder.HasKey(la => la.Id);


            builder.HasOne(x => x.SchoolCourse)
                .WithMany(x => x.Lectures)
                .HasForeignKey(x => x.SchoolCourseId)
                .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
