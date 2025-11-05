
using GradeX.Domain.Entities.Education;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Education
{
    public class AcademicSystemConfiguration : IEntityTypeConfiguration<AcademicSystem>
    {
        public void Configure(EntityTypeBuilder<AcademicSystem> builder)
        {
            builder.ToTable("AcademicSystems");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.NameAr)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(e => e.NameEn)
                .HasMaxLength(200);

            // العلاقات One-to-Many
            builder.HasMany(e => e.AcademicSystemCountry)
                .WithOne(e => e.AcademicSystem)
                .HasForeignKey(e => e.AcademicSystemId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(e => e.AcademicsystemSubSystem)
                .WithOne(e => e.AcademicSystem)
                .HasForeignKey(e => e.AcademicSystemId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes للأداء
            builder.HasIndex(e => e.NameAr);
            builder.HasIndex(e => e.NameEn);
        }
    }
}