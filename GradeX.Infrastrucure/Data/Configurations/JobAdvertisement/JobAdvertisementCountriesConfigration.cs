using GradeX.Domain.Entities.School;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.JobAdvertisement
{
    public class JobAdvertisementCountriesConfigration : IEntityTypeConfiguration<JobAdvertisementCountry>
    {
        public void Configure(EntityTypeBuilder<JobAdvertisementCountry> builder)
        {
            builder.HasOne(ms => ms.LKCountries)
                .WithMany(m => m.JobAdvertisementCountries)
                .HasForeignKey(ms => ms.LKCountryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(ms => ms.JobAdvertisement)
                .WithMany(m => m.JobAdvertisementCountries)
                .HasForeignKey(ms => ms.JobAdvertisementId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
