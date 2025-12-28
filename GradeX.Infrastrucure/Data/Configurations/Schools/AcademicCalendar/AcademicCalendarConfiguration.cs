

using GradeX.Domain.Entities.School;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Schools
{
    public class AcademicCalendarConfiguration : IEntityTypeConfiguration<Domain.Entities.School.AcademicCalendar>
    {
        public void Configure(EntityTypeBuilder<Domain.Entities.School.AcademicCalendar> builder)
        {
            builder.ToTable("AcademicCalendars");

            // Primary Key
            builder.HasKey(la => la.Id);

            // Relationships
            builder.HasOne(la => la.SchoolBranches)
                .WithMany(f => f.AcademicCalendars)
                .HasForeignKey(la => la.SchoolBrancheId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(la => la.LKSchoolStage)
            .WithMany(f => f.AcademicCalendars)
           .HasForeignKey(la => la.LKSchoolStageId)
           .OnDelete(DeleteBehavior.SetNull);

        }
    }
}
