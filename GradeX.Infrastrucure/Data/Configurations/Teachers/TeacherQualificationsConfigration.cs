using GradeX.Domain.Entities.Teachers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Teachers
{
    public class TeacherQualificationsConfigration : IEntityTypeConfiguration<TeacherQualification>
    {
        public void Configure(EntityTypeBuilder<TeacherQualification> builder)
        {
            // Table Name
            builder.ToTable("TeacherQualifications");


            builder.HasOne(tm => tm.Teacher)
                   .WithMany(t => t.Qualifications)
                   .HasForeignKey(tm => tm.TeacherId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(tm => tm.LKQualification)
                   .WithMany(q => q.Qualifications) 
                   .HasForeignKey(tm => tm.LKQualificationId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(tm => tm.LKCountriesUniversity)
                   .WithMany(q => q.TeachersQualification)
                   .HasForeignKey(tm => tm.CountryUniversityId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
