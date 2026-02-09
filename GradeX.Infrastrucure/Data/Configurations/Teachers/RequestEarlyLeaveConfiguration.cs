using GradeX.Domain.Entities.Attendance;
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
                   .IsRequired()
                   .HasMaxLength(500);

            // Attachments Relation
            builder.HasMany(x => x.Attachments)
                   .WithOne(a => a.RequestEarlyLeave)
                   .HasForeignKey(a => a.RequestEarlyLeaveId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}