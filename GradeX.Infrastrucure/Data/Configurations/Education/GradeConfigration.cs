using GradeX.Domain.Entities.Education;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Education
{
    public class GradeConfiguration : IEntityTypeConfiguration<Grade>
    {
        public void Configure(EntityTypeBuilder<Grade> builder)
        {
            builder.ToTable("Grades");

            builder.HasKey(g => g.Id);

            builder.Property(g => g.NameAr)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(g => g.NameEn)
                .HasMaxLength(200);

            builder.Property(g => g.age)
                .HasColumnName("Age");

            builder.HasOne(g => g.AcademicSubSystem)
                .WithMany(a => a.Grades) 
                .HasForeignKey(g => g.AcademicSubSystemId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(g => g.Classrooms)
                .WithOne(c => c.Grade)
                .HasForeignKey(c => c.GradeId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(g => g.BookGrades)
                .WithOne(bg => bg.Grade)
                .HasForeignKey(bg => bg.GradeId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(g => g.NameAr);
            builder.HasIndex(g => g.NameEn);
        }
    }
}