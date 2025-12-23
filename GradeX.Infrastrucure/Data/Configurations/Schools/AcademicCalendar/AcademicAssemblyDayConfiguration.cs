

using GradeX.Domain.Entities.School;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Schools.AcademicCalendar
{
    public class AcademicAssemblyDayConfiguration : IEntityTypeConfiguration<Domain.Entities.School.AcademicAssemblyDay>
    {
        public void Configure(EntityTypeBuilder<AcademicAssemblyDay> builder)
        {
            builder.ToTable("AcademicAssemblyDays");

            // Primary Key
            builder.HasKey(la => la.Id);

            // Relationships
            builder.HasOne(la => la.AcademicAssembly)
                .WithMany(f => f.Days)
                .HasForeignKey(la => la.AcademicAssemblyId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    {
    }
}
