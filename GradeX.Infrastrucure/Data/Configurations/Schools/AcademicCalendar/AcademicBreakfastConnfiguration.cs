

using GradeX.Domain.Entities.School;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Schools.AcademicCalendar
{
    public class AcademicBreakfastConnfiguration : IEntityTypeConfiguration<Domain.Entities.School.AcademicBreakfast>
    {
        public void Configure(EntityTypeBuilder<AcademicBreakfast> builder)
        {
            builder.ToTable("AcademicBreakfasts");

            // Primary Key
            builder.HasKey(la => la.Id);

            // Relationships
            builder.HasOne(la => la.AcademicCalendar)
                .WithMany(f => f.Breakfasts)
                .HasForeignKey(la => la.AcademicCalendarId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
    }
}
