using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using GradeX.Domain.Entities.LookUps.City;

namespace GradeX.Infrastructure.Data.Configurations.Regions
{
    public class CityConfiguration : IEntityTypeConfiguration<City>
    {
        public void Configure(EntityTypeBuilder<City> builder)
        {
            builder.ToTable("Cities");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.ArabicName)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(e => e.EnglishName)
                .IsRequired()
                .HasMaxLength(200);

            builder.HasOne(e => e.Region)
                .WithMany(e => e.Cities)
                .HasForeignKey(e => e.RegionId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasIndex(e => e.EnglishName);
            builder.HasIndex(e => e.ArabicName);
        }
    }
}
