

using GradeX.Domain.Entities.School.SchoolCourse;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Schools.SchoolCourse
{
    public class SchoolCourseClassRoomConfiguration
        : IEntityTypeConfiguration<SchoolCourseClassRoom>
    {
        public void Configure(EntityTypeBuilder<SchoolCourseClassRoom> builder)
        {
            builder.ToTable("SchoolCourseClassRooms");

            builder.HasKey(la => la.Id);


            builder.HasOne(x => x.SchoolCourse)
                .WithMany(x => x.CourseClassRooms)
                .HasForeignKey(x => x.SchoolCourseId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.ClassRoom)
                .WithMany()
                .HasForeignKey(x => x.ClassRoomId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
