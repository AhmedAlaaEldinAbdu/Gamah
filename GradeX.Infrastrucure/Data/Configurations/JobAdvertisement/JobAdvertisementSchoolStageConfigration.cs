using GradeX.Domain.Entities.School;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.JobAdvertisement
{
    public class JobAdvertisementSchoolStageConfigration : IEntityTypeConfiguration<JobAdvertisementSchoolStage>
    {
        public void Configure(EntityTypeBuilder<JobAdvertisementSchoolStage> builder)
        {
            builder.HasOne(ms => ms.LKSchoolStage)
                .WithMany(m => m.JobAdvertisementSchoolStage)
                .HasForeignKey(ms => ms.LKSchoolStageId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(ms => ms.JobAdvertisement)
                .WithMany(m => m.JobAdvertisementSchoolStage)
                .HasForeignKey(ms => ms.JobAdvertisementId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
