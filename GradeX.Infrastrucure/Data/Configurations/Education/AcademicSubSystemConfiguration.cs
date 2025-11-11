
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
            builder.HasMany(e => e.AcademicsystemSubSystem)
                .WithOne(e => e.AcademicSubSystem)
                .HasForeignKey(e => e.AcademicSubSystemId)
                .OnDelete(DeleteBehavior.Cascade);

            // إذا كان لديك علاقة مع Grades
            builder.HasMany(e => e.Grades)
                .WithOne(e=>e.AcademicSubSystem) // ضع الـ Navigation Property هنا إذا كان موجوداً
                .HasForeignKey(e => e.AcademicSubSystemId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(e => e.NameAr);
            builder.HasIndex(e => e.NameEn);


        }
    }
}