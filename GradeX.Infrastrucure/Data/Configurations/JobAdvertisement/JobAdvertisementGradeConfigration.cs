using GradeX.Domain.Entities.School;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.JobAdvertisement
{
    public class JobAdvertisementGradeConfigration : IEntityTypeConfiguration<JobAdvertisementGrade>
    {
        public void Configure(EntityTypeBuilder<JobAdvertisementGrade> builder)
        {
            builder.HasOne(ms => ms.Grade)
            .WithMany(m => m.JobAdvertisementGrade)
            .HasForeignKey(ms => ms.GradeId)
            .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(ms => ms.JobAdvertisement)
                .WithMany(m => m.JobAdvertisementGrade)
                .HasForeignKey(ms => ms.JobAdvertisementId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
