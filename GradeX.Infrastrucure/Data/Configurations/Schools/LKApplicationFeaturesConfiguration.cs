using GradeX.Domain.Entities.LookUps;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Persistence.Configurations.LookUps
{
    public class LKApplicationFeaturesConfiguration : IEntityTypeConfiguration<LKApplicationFeatures>
    {
        public void Configure(EntityTypeBuilder<LKApplicationFeatures> builder)
        {
            // Table Name
            builder.ToTable("LKApplicationFeatures");

            // Primary Key
            builder.HasKey(af => af.Id);

            // Properties Configuration
            builder.Property(af => af.ArabicName)
                .IsRequired()
                .HasMaxLength(100);

            // Relationships are configured in SchoolConfiguration

            // Indexes
            builder.HasIndex(af => af.EnglishName)
                .IsUnique();
            builder.HasIndex(af => af.IsSeed);
        }
    }
}