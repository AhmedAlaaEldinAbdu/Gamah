
using GradeX.Domain.Entities.Education;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Education
{
    public class AcademicSubSystemConfiguration : IEntityTypeConfiguration<AcademicSubSystem>
    {
        public void Configure(EntityTypeBuilder<AcademicSubSystem> builder)
        {
            builder.ToTable("AcademicSubSystems");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.NameAr)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(e => e.NameEn)
                .IsRequired()
                .HasMaxLength(200);

            // العلاقات One-to-Many
            builder.HasMany(e => e.AcademicsystemSubSystems)
                .WithOne(e => e.AcademicSubSystem)
                .HasForeignKey(e => e.AcademicSubSystemId)
                .OnDelete(DeleteBehavior.Restrict);

            // إذا كان لديك علاقة مع Grades
            builder.HasMany(a => a.Grades)
                .WithOne(g => g.AcademicSubSystem)
                .HasForeignKey(g => g.AcademicSubSystemId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);


            builder.HasIndex(e => e.NameAr);
            builder.HasIndex(e => e.NameEn);


        }
    }
}