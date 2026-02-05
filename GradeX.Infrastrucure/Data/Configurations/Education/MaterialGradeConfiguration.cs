using GradeX.Domain.Entities.Education;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Persistence.Configurations.Education
{
    public class MaterialGradeConfiguration : IEntityTypeConfiguration<MaterialGrade>
    {
        public void Configure(EntityTypeBuilder<MaterialGrade> builder)
        {
            builder.ToTable("MaterialGrades");

            builder.HasKey(ms => ms.Id);

            builder.HasOne(ms => ms.Grade)
                .WithMany(m=>m.MaterialGrades)
                .HasForeignKey(ms => ms.GradeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(ms => ms.material)
                .WithMany(m => m.MaterialGrades)
                .HasForeignKey(ms => ms.materialId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
