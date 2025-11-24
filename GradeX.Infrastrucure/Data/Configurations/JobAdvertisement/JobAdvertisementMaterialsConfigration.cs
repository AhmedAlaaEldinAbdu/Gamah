using GradeX.Domain.Entities.School;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.JobAdvertisement
{
    public class JobAdvertisementMaterialsConfigration : IEntityTypeConfiguration<JobAdvertismentMaterial>
    {
        public void Configure(EntityTypeBuilder<JobAdvertismentMaterial> builder)
        {
            builder.HasOne(ms => ms.Material)
                .WithMany(m => m.JobAdvertismentMaterials)
                .HasForeignKey(ms => ms.MaterialId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(ms => ms.JobAdvertisement)
                .WithMany(m => m.JobAdvertismentMaterials)
                .HasForeignKey(ms => ms.JobAdvertisementId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
