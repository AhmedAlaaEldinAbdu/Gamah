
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

            builder.Property(e => e.Type)
                .IsRequired()
                .HasConversion<string>();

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
            builder.HasIndex(e => e.Type);
        }
    }
}