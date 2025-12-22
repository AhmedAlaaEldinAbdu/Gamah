using GradeX.Domain.Entities.Calendar;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Calendar
{
    public class MonthlyCalendarClassConfiguration
        : IEntityTypeConfiguration<MonthlyCalendarClass>
    {
        public void Configure(EntityTypeBuilder<MonthlyCalendarClass> builder)
        {
            builder.ToTable("MonthlyCalendarClasses");

            builder.HasKey(x => new
            {
                x.MonthlyCalendarId,
                x.ClassroomId
            });

            builder.HasOne(x => x.MonthlyCalendar)
                   .WithMany(x => x.MonthlyCalendarClass)
                   .HasForeignKey(x => x.MonthlyCalendarId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Classroom)
                   .WithMany(x => x.MonthlyCalendarClass)
                   .HasForeignKey(x => x.ClassroomId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
