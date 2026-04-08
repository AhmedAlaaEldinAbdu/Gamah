using GradeX.Domain.Entities.Attendance;
using GradeX.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Persistence.Configurations.Attendance
{
    public class RequestEarlyLeaveConfiguration : IEntityTypeConfiguration<RequestEarlyLeave>
    {
        public void Configure(EntityTypeBuilder<RequestEarlyLeave> builder)
        {
            builder.ToTable("RequestEarlyLeaves");

            builder.HasKey(x => x.Id);

            //Attendance Relation
            builder.HasOne(x => x.Attendance)
                   .WithMany(s => s.RequestEarlyLeaves)
                   .HasForeignKey(x => x.AttendanceId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Teacher Relation
            builder.HasOne(x => x.Teacher)
                   .WithMany(t => t.RequestEarlyLeaves)
                   .HasForeignKey(x => x.TeacherId)
                   .OnDelete(DeleteBehavior.Restrict);

            // School Relation
            builder.HasOne(x => x.SchoolBranch)
                   .WithMany(s => s.RequestEarlyLeaves)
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

            // لمنع تكرار طلب لنفس المدرس في نفس اليوم
            builder.HasIndex(x => new { x.TeacherId, x.Date });

            // Attachments Relation
            builder.HasMany(x => x.Attachments)
                   .WithOne(a => a.RequestEarlyLeave)
                   .HasForeignKey(a => a.RequestEarlyLeaveId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}