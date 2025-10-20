using GradeX.Domain.Entities.LookUps;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Persistence.Configurations.School
{
    public class LKFacilitiesConfiguration : IEntityTypeConfiguration<LKFacilities>
    {
        public void Configure(EntityTypeBuilder<LKFacilities> builder)
        {
            // Table Name
            builder.ToTable("LKFacilities");

            // Primary Key
            builder.HasKey(f => f.Id);

            builder.Property(e => e.ArabicName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(e => e.EnglishName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(f => f.Description)
                .HasMaxLength(500);

            builder.Property(f => f.ImageUrl)
                .HasMaxLength(500);

            // Relationships
            builder.HasOne(f => f.School)
                .WithMany(s => s.Facilities)
                .HasForeignKey(f => f.SchoolId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(f => f.LicensesAttachmentsFacilities)
                .WithOne(la => la.LKFacilities)
                .HasForeignKey(la => la.LKFacilitieId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            builder.HasIndex(f => f.SchoolId);
            builder.HasIndex(f => f.ArabicName);
            builder.HasIndex(f => f.EnglishName);
        }
    }
}