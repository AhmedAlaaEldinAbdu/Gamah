using GradeX.Domain.Entities.DailyReports;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.DailyReports
{


    public class DailyReportConfiguration : IEntityTypeConfiguration<DailyReport>
    {
        public void Configure(EntityTypeBuilder<DailyReport> builder)
        {
            builder.ToTable("DailyReports");

            builder.HasKey(x => x.Id);

            // Teacher Relation
            builder.HasOne(x => x.Teacher)
                   .WithMany(x=>x.DailyReports)
                   .HasForeignKey(x => x.TeacherId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Classroom Relation
            builder.HasOne(x => x.Classroom)
                   .WithMany(x => x.DailyReports)
                   .HasForeignKey(x => x.ClassroomId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Grade Relation
            builder.HasOne(x => x.Grade)
                   .WithMany(x => x.DailyReports)
                   .HasForeignKey(x => x.GradeId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Enum Properties
            builder.Property(x => x.AssignmentType)
                   .IsRequired();

            builder.Property(x => x.AcademicLevel)
                   .IsRequired();

            builder.Property(x => x.BehaviorLevel)
                   .IsRequired();

            builder.Property(x => x.HealthLevel)
                   .IsRequired();

      
        }
    }

}
