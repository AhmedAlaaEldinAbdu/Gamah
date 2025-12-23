
using GradeX.Domain.Entities.School;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Schools.AcademicCalendar
{
    public class AcademicBreakConfiguration : IEntityTypeConfiguration<Domain.Entities.School.AcademicBreak>
    {
        public void Configure(EntityTypeBuilder<AcademicBreak> builder)
        {
            builder.ToTable("AcademicBreaks");

            // Primary Key
            builder.HasKey(la => la.Id);

            // Relationships
            builder.HasOne(la => la.AcademicCalendar)
                .WithMany(f => f.Breaks)
                .HasForeignKey(la => la.AcademicCalendarId)
                .OnDelete(DeleteBehavior.Cascade);
        
        }
    }
}
