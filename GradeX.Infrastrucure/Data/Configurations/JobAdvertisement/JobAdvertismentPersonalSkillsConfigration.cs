using GradeX.Domain.Entities.School;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.JobAdvertisement
{
    public class JobAdvertismentPersonalSkillsConfigration : IEntityTypeConfiguration<JobAdvertismentPersonalSkills>
    {
        public void Configure(EntityTypeBuilder<JobAdvertismentPersonalSkills> builder)
        {
            builder.HasOne(ms => ms.PersonalSkills)
                .WithMany(m => m.JobAdvertismentPersonalSkills)
                .HasForeignKey(ms => ms.PersonalSkillsId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(ms => ms.JobAdvertisement)
                .WithMany(m => m.JobAdvertismentPersonalSkills)
                .HasForeignKey(ms => ms.JobAdvertismentId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
