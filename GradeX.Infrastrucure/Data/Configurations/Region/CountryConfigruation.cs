using GradeX.Domain.Entities.LookUps;
using GradeX.Domain.Entities.LookUps.City;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Regions
{
    public class CountryConfigruation : IEntityTypeConfiguration<LKCountries>
    {
        public void Configure(EntityTypeBuilder<LKCountries> builder)
        {
            builder.ToTable("LKCountries");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.ArabicName)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(e => e.EnglishName)
                .IsRequired()
                .HasMaxLength(200);

            builder.HasMany(e => e.Users)
                .WithOne(e => e.lKCountries)
                .HasForeignKey(e => e.LKCountryId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasIndex(e => e.EnglishName);
            builder.HasIndex(e => e.ArabicName);
        }
    }
}
