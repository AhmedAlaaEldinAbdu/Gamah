using GradeX.Domain.Entities.School;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.JobAdvertisement
{
    public class JobAdvertisementLanguagesConfigration : IEntityTypeConfiguration<JobAdvertisementLanguage>
    {
        public void Configure(EntityTypeBuilder<JobAdvertisementLanguage> builder)
        {
            builder.HasOne(ms => ms.LKLanguage)
            .WithMany(m => m.JobAdvertisementLanguages)
            .HasForeignKey(ms => ms.LKLanguageId)
            .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(ms => ms.LKLanguageLevel)
            .WithMany(m => m.JobAdvertisementLanguages)
            .HasForeignKey(ms => ms.LKLanguageLevelId)
            .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(ms => ms.JobAdvertisement)
                .WithMany(m => m.JobAdvertisementLanguages)
                .HasForeignKey(ms => ms.JobAdvertisementId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
