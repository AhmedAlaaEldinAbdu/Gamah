using GradeX.Domain.Entities.School;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Schools
{
    public class AcademicSystemSchoolConfiguration : IEntityTypeConfiguration<AcademicSystemSchool>
    {
        public void Configure(EntityTypeBuilder<AcademicSystemSchool> builder)
        {
            builder.ToTable("AcademicSystemSchools");

            // لو BaseAuditableEntity عنده Id (Guid) خليها Key
            builder.HasKey(x => x.Id);

            builder.Property(x => x.AcademicSystemId).IsRequired();
            builder.Property(x => x.SchoolId).IsRequired();

            // منع التكرار: نفس المدرسة ما ينفعش يتسجل لها نفس النظام مرتين
            builder.HasIndex(x => new { x.SchoolId, x.AcademicSystemId })
                   .IsUnique();

            builder.HasOne(x => x.School)
                   .WithMany(s => s.AcademicSystemSchools)   // لازم تضيفها في School
                   .HasForeignKey(x => x.SchoolId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.AcademicSystem)
                   .WithMany(a => a.AcademicSystemSchools)   // لازم تضيفها في AcademicSystem
                   .HasForeignKey(x => x.AcademicSystemId)
                   .OnDelete(DeleteBehavior.Restrict); // أو Cascade حسب منطقك
        }
    }
}
