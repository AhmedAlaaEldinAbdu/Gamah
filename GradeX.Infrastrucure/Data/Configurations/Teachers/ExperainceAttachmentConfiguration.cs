using GradeX.Domain.Entities.Teachers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Persistence.Configurations.Teachers
{
    public class ExperainceAttachmentConfiguration : IEntityTypeConfiguration<ExperainceAttachment>
    {
        public void Configure(EntityTypeBuilder<ExperainceAttachment> builder)
        {
            // Table Name
            builder.ToTable("ExperainceAttachments");

            // Primary Key
            builder.HasKey(ea => ea.Id);

            // Relationship with Experaince
            builder.HasOne(ea => ea.Experaince)
                   .WithMany(e => e.ExperainceAttachments) // نفترض أن Experaince عنده ICollection<ExperainceAttachment> Attachments
                   .HasForeignKey(ea => ea.ExperainceId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Properties
            builder.Property(ea => ea.FilePath)
                   .IsRequired()
                   .HasMaxLength(500);

            // Auditable fields موجودة في BaseAuditableEntity
        }
    }
}
