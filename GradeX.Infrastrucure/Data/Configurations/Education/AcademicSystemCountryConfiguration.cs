

using GradeX.Domain.Entities.Education;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Education
{
    public class AcademicSystemCountryConfiguration : IEntityTypeConfiguration<AcademicSystemCountry>
    {
        public void Configure(EntityTypeBuilder<AcademicSystemCountry> builder)
        {
            builder.ToTable("AcademicSystemCountries");

            builder.HasKey(e => e.Id);

            // Composite Key بديل إذا أردت
            // builder.HasKey(e => new { e.AcademicSystemId, e.LKCountryId });

            // العلاقة مع AcademicSystem
            builder.HasOne(e => e.AcademicSystem)
                .WithMany(e => e.AcademicSystemCountry)
                .HasForeignKey(e => e.AcademicSystemId)
                .OnDelete(DeleteBehavior.Cascade);

            // العلاقة مع LKCountries
            builder.HasOne(e => e.lKCountries)
                .WithMany(e => e.AcademicSystemCountry)
                .HasForeignKey(e => e.LKCountryId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes للأداء
            builder.HasIndex(e => e.AcademicSystemId);
            builder.HasIndex(e => e.LKCountryId);
            builder.HasIndex(e => new { e.AcademicSystemId, e.LKCountryId }).IsUnique(); // لمنع التكرار
        }
    }
}