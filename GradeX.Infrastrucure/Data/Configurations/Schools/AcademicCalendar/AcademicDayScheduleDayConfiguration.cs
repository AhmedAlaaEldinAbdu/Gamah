

using GradeX.Domain.Entities.School;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Schools.AcademicCalendar
{
    public class AcademicDayScheduleDayConfiguration : IEntityTypeConfiguration<Domain.Entities.School.AcademicDayScheduleDay>
    {
        public void Configure(EntityTypeBuilder<AcademicDayScheduleDay> builder)
        {
            builder.ToTable("AcademicDayScheduleDays");

            // Primary Key
            builder.HasKey(la => la.Id);

            // Relationships
            builder.HasOne(la => la.AcademicDaySchedule)
                .WithMany(f => f.Days)
                .HasForeignKey(la => la.AcademicDayScheduleId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
