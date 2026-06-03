using GradeX.Domain.Entities.Attendance;
using GradeX.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Persistence.Configurations.Attendance
{
    public class StudentRequestEarlyLeaveConfiguration : IEntityTypeConfiguration<StudentRequestEarlyLeave>
    {
        public void Configure(EntityTypeBuilder<StudentRequestEarlyLeave> builder)
        {
            builder.ToTable("StudentRequestEarlyLeaves");
            builder.HasKey(x => x.Id);

            //Attendance Relation
            builder.HasOne(x => x.Attendance)
                   .WithMany(s => s.StudentRequestEarlyLeaves)
                   .HasForeignKey(x => x.AttendanceId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Student Relation
            builder.HasOne(x => x.Student)
                   .WithMany(t => t.StudentRequestEarlyLeaves)
                   .HasForeignKey(x => x.StudentId)
                   .OnDelete(DeleteBehavior.Restrict);

            // School Relation
            builder.HasOne(x => x.SchoolBranch)
                   .WithMany(s => s.StudentRequestEarlyLeaves)
                   .HasForeignKey(x => x.SchoolBranchId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Properties
            builder.Property(x => x.Date)
                   .IsRequired();

            builder.Property(x => x.FromTime)
                   .IsRequired();

            builder.Property(x => x.ToTime)
                   .IsRequired();

            builder.Property(x => x.Reason)
                   .HasMaxLength(500);

            builder.Property(x => x.Status)
           .IsRequired()
           .HasConversion<int>()
           .HasDefaultValue(RequestStatus.Pending);

            // لمنع تكرار طلب لنفس الطالب في نفس اليوم
            builder.HasIndex(x => new { x.StudentId, x.Date });

            // Attachments Relation
            builder.HasMany(x => x.Attachments)
                   .WithOne(a => a.StudentRequestEarlyLeave)
                   .HasForeignKey(a => a.StudentRequestEarlyLeaveId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}