
using GradeX.Domain.Entities.Education;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Education
{
    public class AcademicsystemSubSystemConfiguration : IEntityTypeConfiguration<AcademicsystemSubSystem>
    {
        public void Configure(EntityTypeBuilder<AcademicsystemSubSystem> builder)
        {
            builder.ToTable("AcademicsystemSubSystems");

            builder.HasKey(e => e.Id);

            // Composite Key بديل
            // builder.HasKey(e => new { e.AcademicSystemId, e.AcademicSubSystemId });

            // العلاقة مع AcademicSystem
            builder.HasOne(e => e.AcademicSystem)
                .WithMany(e => e.AcademicsystemSubSystem)
                .HasForeignKey(e => e.AcademicSystemId)
                .OnDelete(DeleteBehavior.Cascade);

            // العلاقة مع AcademicSubSystem
            builder.HasOne(e => e.AcademicSubSystem)
                .WithMany(e => e.AcademicsystemSubSystems)
                .HasForeignKey(e => e.AcademicSubSystemId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes للأداء
            builder.HasIndex(e => e.AcademicSystemId);
            builder.HasIndex(e => e.AcademicSubSystemId);
            builder.HasIndex(e => new { e.AcademicSystemId, e.AcademicSubSystemId }).IsUnique();
        }
    }
}