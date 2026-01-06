using GradeX.Domain.Entities.Teachers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Persistence.Configurations.Teachers
{
    public class TeacherMaterialConfiguration : IEntityTypeConfiguration<TeacherMaterial>
    {
        public void Configure(EntityTypeBuilder<TeacherMaterial> builder)
        {
            // Table Name
            builder.ToTable("TeacherMaterials");

            // Relationship with Teacher
            builder.HasOne(tm => tm.Teacher)
                   .WithMany(t => t.TeacherMaterials)
                   .HasForeignKey(tm => tm.TeacherId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Relationship with Material
            builder.HasOne(tm => tm.Material)
                   .WithMany(t => t.TeacherMaterials) 
                   .HasForeignKey(tm => tm.MaterialId)
                   .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
