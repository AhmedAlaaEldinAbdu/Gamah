using GradeX.Domain.Entities.School;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Persistence.Configurations.School
{
    public class LicensesAttachmentConfiguration : IEntityTypeConfiguration<LicensesAttachment>
    {
        public void Configure(EntityTypeBuilder<LicensesAttachment> builder)
        {
            // Table Name
            builder.ToTable("LicensesAttachmentsSchool");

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
            builder.HasOne(la => la.School)
                .WithMany(s => s.LicensesAttachments)
                .HasForeignKey(la => la.SchoolId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            builder.HasIndex(la => la.SchoolId);
            builder.HasIndex(la => la.FileName);
        }
    }
}