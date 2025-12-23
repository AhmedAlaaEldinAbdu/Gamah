

using GradeX.Domain.Entities.School;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Schools.AcademicCalendar
{
    public class AcademicAssemblyConfiguration : IEntityTypeConfiguration<Domain.Entities.School.AcademicAssembly>
    {
        public void Configure(EntityTypeBuilder<AcademicAssembly> builder)
        {
            builder.ToTable("AcademicAssemblies");

            // Primary Key
            builder.HasKey(la => la.Id);

            // Relationships
            builder.HasOne(la => la.AcademicCalendar)
                .WithMany(f => f.Assemblies)
                .HasForeignKey(la => la.AcademicCalendarId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    
    }
}
