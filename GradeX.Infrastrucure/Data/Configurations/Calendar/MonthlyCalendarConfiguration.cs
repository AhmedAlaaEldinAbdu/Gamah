using GradeX.Domain.Entities.Calendar;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Calendar
{
    public class MonthlyCalendarConfiguration
        : IEntityTypeConfiguration<MonthlyCalendar>
    {
        public void Configure(EntityTypeBuilder<MonthlyCalendar> builder)
        {
            builder.ToTable("MonthlyCalendars");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.NameAr)
                   .HasMaxLength(200)
                   .IsRequired();

            builder.Property(x => x.NameEn)
                   .HasMaxLength(200)
                   .IsRequired();

            builder.Property(x => x.Day)
                   .IsRequired();

            builder.Property(x => x.Duration)
                   .IsRequired()
                   .HasConversion<int>(); // enum -> int

            builder.Property(x => x.StartTime)
                   .IsRequired(false);

            builder.Property(x => x.EndTime)
                   .IsRequired(false);

            builder.HasOne(x => x.SchoolBranches)
                   .WithMany(x=>x.MonthlyCalendar)
                   .HasForeignKey(x => x.SchoolBranchesId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
