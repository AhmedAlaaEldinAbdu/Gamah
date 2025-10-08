using GradeX.Domain.Entities.LookUps;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Persistence.Configurations.LookUps
{
    public class LKCountriesConfiguration : IEntityTypeConfiguration<LKCountries>
    {
        public void Configure(EntityTypeBuilder<LKCountries> builder)
        {
            // Table Name
            builder.ToTable("LKCountries");

            // Primary Key
            builder.HasKey(c => c.Id);

            // Properties Configuration
            builder.Property(c => c.ArabicName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.CountryCode)
                .IsRequired()
                .HasMaxLength(5);

            builder.Property(c => c.AreaCode)
                .IsRequired()
                .HasMaxLength(5);

            builder.Property(c => c.flag)
                .HasMaxLength(500);

            // Relationships are configured in SchoolBranchesConfiguration

            // Indexes
            builder.HasIndex(c => c.EnglishName)
                .IsUnique();
            builder.HasIndex(c => c.CountryCode)
                .IsUnique();
            builder.HasIndex(c => c.IsSeed);
        }
    }
}