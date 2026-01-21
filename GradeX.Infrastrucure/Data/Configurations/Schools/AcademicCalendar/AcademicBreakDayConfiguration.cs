

using GradeX.Domain.Entities.School;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Schools.AcademicCalendar
{
    public class AcademicBreakDayConfiguration : IEntityTypeConfiguration<Domain.Entities.School.AcademicBreakDay>
    {
        public void Configure(EntityTypeBuilder<AcademicBreakDay> builder)
        {
            builder.ToTable("AcademicBreakDays");

            // Primary Key
            builder.HasKey(la => la.Id);

            // Relationships
            builder.HasOne(la => la.AcademicBreak)
                .WithMany(f => f.Days)
                .HasForeignKey(la => la.AcademicBreakId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
