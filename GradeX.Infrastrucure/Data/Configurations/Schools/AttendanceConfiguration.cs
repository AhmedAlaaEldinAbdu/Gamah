
using GradeX.Domain.Entities.School;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Schools
{
    public class AttendanceConfiguration : IEntityTypeConfiguration<Attendance>
    {
        public void Configure(EntityTypeBuilder<Attendance> builder)
        {
            builder.ToTable("Attendances");

            // Primary Key
            builder.HasKey(la => la.Id);

            // Relationships
            builder.HasOne(la => la.Teacher)
                .WithMany(f => f.Attendances)
                .HasForeignKey(la => la.TeacherId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(la => la.Student)
               .WithMany(f => f.Attendances)
               .HasForeignKey(la => la.StudentId)
               .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
