using GradeX.Domain.Entities.School;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.JobAdvertisement
{
    internal class JobAdvertismentTechnicalSkillsConfigartion : IEntityTypeConfiguration<JobAdvertismentTechnicalSkills>
    {
        public void Configure(EntityTypeBuilder<JobAdvertismentTechnicalSkills> builder)
        {
            builder.HasOne(ms => ms.TechnicalApp)
                .WithMany(m => m.JobAdvertismentTechnicalSkills)
                .HasForeignKey(ms => ms.TechnicalAppId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(ms => ms.JobAdvertisement)
                .WithMany(m => m.JobAdvertismentTechnicalSkills)
                .HasForeignKey(ms => ms.JobAdvertismentId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
