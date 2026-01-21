using GradeX.Domain.Entities.School;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Schools
{
    public class LicensesAttachmentsFacilitiesConfigration : IEntityTypeConfiguration<LicensesAttachmentsFacilities>
    {
        public void Configure(EntityTypeBuilder<LicensesAttachmentsFacilities> builder)
        {
            // Table Name
            builder.ToTable("LicensesAttachmentsFacilities");

            // Primary Key
            builder.HasKey(la => la.Id);

            // Properties Configuration
            builder.Property(la => la.FileName)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(la => la.FileUrl)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(la => la.AttachmentName)
                .HasMaxLength(200);

            // Relationships
            builder.HasOne(la => la.LKFacilities)
                .WithMany(f => f.LicensesAttachmentsFacilities)
                .HasForeignKey(la => la.LKFacilitieId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            builder.HasIndex(la => la.LKFacilitieId);
            builder.HasIndex(la => la.FileName);
        }
    }
}
