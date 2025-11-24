using GradeX.Domain.Entities.School;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.JobAdvertisement
{
    public class JobAdvertisementQualificationsConfigration : IEntityTypeConfiguration<JobAdvertisementQualification>
    {
        public void Configure(EntityTypeBuilder<JobAdvertisementQualification> builder)
        {
            builder.HasOne(ms => ms.LKQualification)
                .WithMany(m => m.JobAdvertisementQualifications)
                .HasForeignKey(ms => ms.LKQualificationId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(ms => ms.JobAdvertisement)
                .WithMany(m => m.JobAdvertisementQualifications)
                .HasForeignKey(ms => ms.JobAdvertisementId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
