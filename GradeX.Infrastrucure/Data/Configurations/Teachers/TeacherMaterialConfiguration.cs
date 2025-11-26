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

            // Composite Key
            builder.HasKey(tm => new { tm.TeacherId, tm.MaterialId });

            // Relationship with Teacher
            builder.HasOne(tm => tm.Teacher)
                   .WithMany(t => t.TeacherMaterials)
                   .HasForeignKey(tm => tm.TeacherId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Relationship with Material
            builder.HasOne(tm => tm.Material)
                   .WithMany() // نفترض أن Material ليس له ICollection<TeacherMaterial>
                   .HasForeignKey(tm => tm.MaterialId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Optional: Additional properties can be configured here
        }
    }
}
