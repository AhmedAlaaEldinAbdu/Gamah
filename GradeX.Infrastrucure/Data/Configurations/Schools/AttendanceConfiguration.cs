using GradeX.Domain.Entities.Attendance;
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
                .WithMany(t => t.Attendances)
                .HasForeignKey(la => la.TeacherId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(la => la.Student)
               .WithMany(s => s.Attendances)
               .HasForeignKey(la => la.StudentId)
               .OnDelete(DeleteBehavior.SetNull);

            builder.HasMany(la => la.Attachments)
               .WithOne(s => s.Attendance)
               .HasForeignKey(la => la.AttendanceId)
               .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
