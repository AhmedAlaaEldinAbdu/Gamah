using GradeX.Domain.Entities.Calendar;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Calendar
{
    public class MonthlyCalendarGradeConfiguration
        : IEntityTypeConfiguration<MonthlyCalendarGrade>
    {
        public void Configure(EntityTypeBuilder<MonthlyCalendarGrade> builder)
        {
            builder.ToTable("MonthlyCalendarGrades");

            builder.HasKey(x => new
            {
                x.MonthlyCalendarId,
                x.GradeId
            });

            builder.HasOne(x => x.MonthlyCalendar)
                   .WithMany(x => x.MonthlyCalendarGrade)
                   .HasForeignKey(x => x.MonthlyCalendarId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Grade)
                   .WithMany(x => x.MonthlyCalendarGrade)
                   .HasForeignKey(x => x.GradeId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
