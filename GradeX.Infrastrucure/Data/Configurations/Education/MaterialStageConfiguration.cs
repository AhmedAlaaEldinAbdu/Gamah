using GradeX.Domain.Entities.Education;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Persistence.Configurations.Education
{
    public class MaterialStageConfiguration : IEntityTypeConfiguration<MaterialStage>
    {
        public void Configure(EntityTypeBuilder<MaterialStage> builder)
        {
            builder.ToTable("MaterialStages");

            builder.HasKey(ms => ms.Id);

            builder.HasOne(ms => ms.lKSchoolStage)
                .WithMany(m=>m.MaterialStages)
                .HasForeignKey(ms => ms.lKSchoolStageId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(ms => ms.material)
                .WithMany(m => m.MaterialStages)
                .HasForeignKey(ms => ms.materialId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
