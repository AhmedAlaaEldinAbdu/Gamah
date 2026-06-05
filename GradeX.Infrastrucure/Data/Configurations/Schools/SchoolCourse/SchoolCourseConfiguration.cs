

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Schools.SchoolCourse
{
    public class SchoolCourseConfiguration : IEntityTypeConfiguration<Domain.Entities.School.SchoolCourse.SchoolCourse>
    {
        public void Configure(EntityTypeBuilder<Domain.Entities.School.SchoolCourse.SchoolCourse> builder)
        {
            builder.ToTable("SchoolCourses");
            // primary key

            builder.HasKey(la => la.Id);

            builder.HasOne(x => x.Material)
                    .WithMany()
                    .HasForeignKey(x => x.MaterialId)
                    .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Teacher)
                .WithMany()
                .HasForeignKey(x => x.TeacherId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.SchoolBranche)
                .WithMany()
                .HasForeignKey(x => x.SchoolBrancheId)
                .OnDelete(DeleteBehavior.Restrict);


        }
    }
}
