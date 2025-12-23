

using GradeX.Domain.Entities.School;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Schools.AcademicCalendar
{
    public class AcademicCalendarStageConfiguration : IEntityTypeConfiguration<Domain.Entities.School.AcademicCalendarStage>
    {
        public void Configure(EntityTypeBuilder<AcademicCalendarStage> builder)
        {
            builder.ToTable("AcademicCalendarStages");

            // Primary Key
            builder.HasKey(la => la.Id);

            // Relationships
            builder.HasOne(la => la.AcademicCalendar)
                .WithMany(f => f.Stages)
                .HasForeignKey(la => la.AcademicCalendarId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(la => la.LKSchoolStage)
                .WithMany(f => f.AcademicCalendarStages)
               .HasForeignKey(la => la.LKSchoolStageId)
               .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
