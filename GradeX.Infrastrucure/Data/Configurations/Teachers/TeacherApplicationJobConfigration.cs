using GradeX.Domain.Entities.Teachers;
using GradeX.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Teachers
{
    public class TeacherApplicationJobConfigration
        : IEntityTypeConfiguration<TeacherApplicationJob>
    {
        public void Configure(EntityTypeBuilder<TeacherApplicationJob> builder)
        {
            builder.ToTable("TeacherApplicationJobs");

            builder.HasKey(x => x.Id);

            // Relationships
            builder.HasOne(x => x.Teacher)
                   .WithMany(t => t.TeacherApplicationJobs) 
                   .HasForeignKey(x => x.TeacherId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.JobAdvertisement)
                   .WithMany(j => j.TeacherApplicationJobs)
                   .HasForeignKey(x => x.JobAdvertismentId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Properties
            builder.Property(x => x.Status)
                   .IsRequired()
                   .HasDefaultValue(ApplicationStatus.Pending)
                   .HasConversion<int>();

            builder.Property(x => x.NoticePeriod)
                   .IsRequired()
                   .HasConversion<int>();

            builder.Property(x => x.NoticePeriodDate)
                   .IsRequired(false);

            builder.Property(x => x.UseProfileResume)
                   .IsRequired();

            builder.Property(x => x.ResumeFile)
                   .HasMaxLength(500)
                   .IsRequired(false);

            builder.Property(x => x.Note)
                   .HasMaxLength(1000)
                   .IsRequired(false);

            builder.HasIndex(x => new { x.TeacherId, x.JobAdvertismentId })
                   .IsUnique(); // يمنع التقديم مرتين على نفس الوظيفة
        }
    }
}