using GradeX.Domain.Entities.School;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.JobAdvertisement
{
    public class JobAdvertisementJobBenefitConfigration : IEntityTypeConfiguration<JobAdvertisementJobBenefit>
    {
        public void Configure(EntityTypeBuilder<JobAdvertisementJobBenefit> builder)
        {
            builder.HasOne(ms => ms.LKJobBenefit)
            .WithMany(m => m.JobAdvertisementLKJobBenefit)
            .HasForeignKey(ms => ms.LKJobBenefitId)
            .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(ms => ms.JobAdvertisement)
                .WithMany(m => m.JobAdvertisementLKJobBenefit)
                .HasForeignKey(ms => ms.JobAdvertisementId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
