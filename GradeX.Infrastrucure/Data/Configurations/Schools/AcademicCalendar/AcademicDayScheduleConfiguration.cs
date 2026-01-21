

using GradeX.Domain.Entities.School;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Schools.AcademicCalendar
{
    public class AcademicDayScheduleConfiguration : IEntityTypeConfiguration<Domain.Entities.School.AcademicDaySchedule>
    {
        public void Configure(EntityTypeBuilder<AcademicDaySchedule> builder)
        {
            builder.ToTable("AcademicDaySchedules");

            // Primary Key
            builder.HasKey(la => la.Id);

            // Relationships
            builder.HasOne(la => la.AcademicCalendar)
                .WithMany(f => f.DaySchedules)
                .HasForeignKey(la => la.AcademicCalendarId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
