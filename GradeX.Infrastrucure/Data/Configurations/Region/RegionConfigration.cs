using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using GradeX.Domain.Entities.LookUps.City;

namespace GradeX.Infrastructure.Data.Configurations.Regions
{
    public class RegionConfiguration : IEntityTypeConfiguration<Domain.Entities.LookUps.City.Region>
    {
        public void Configure(EntityTypeBuilder<Domain.Entities.LookUps.City.Region> builder)
        {
            builder.ToTable("Regions");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.ArabicName)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(e => e.EnglishName)
                .IsRequired()
                .HasMaxLength(200);

            builder.HasMany(e => e.Cities)
                .WithOne(e => e.Region)
                .HasForeignKey(e => e.RegionId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasIndex(e => e.EnglishName);
            builder.HasIndex(e => e.ArabicName);
        }
    }
}
