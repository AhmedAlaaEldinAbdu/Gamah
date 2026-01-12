using GradeX.Domain.Entities.School;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Schools
{
    public class AcademicSubSystemSchoolConfiguration : IEntityTypeConfiguration<AcademicSubSystemSchool>
    {
        public void Configure(EntityTypeBuilder<AcademicSubSystemSchool> builder)
        {
            builder.ToTable("AcademicSubSystemSchools");

            // لو BaseAuditableEntity فيه Id
            builder.HasKey(x => x.Id);

            builder.Property(x => x.SchoolId).IsRequired();
            builder.Property(x => x.AcademicSubSystemId).IsRequired();

            // منع التكرار
            builder.HasIndex(x => new { x.SchoolId, x.AcademicSubSystemId })
                   .IsUnique();

            builder.HasOne(x => x.School)
                   .WithMany(s => s.AcademicSubSystemSchools) // هتضيفها في School
                   .HasForeignKey(x => x.SchoolId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.AcademicSubSystem)
                   .WithMany(a => a.AcademicSubSystemSchools) // هتضيفها في AcademicSubSystem
                   .HasForeignKey(x => x.AcademicSubSystemId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
