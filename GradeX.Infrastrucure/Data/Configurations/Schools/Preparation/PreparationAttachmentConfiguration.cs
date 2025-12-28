

using GradeX.Domain.Entities.School;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Schools.Preparation
{
    public class PreparationAttachmentConfiguration : IEntityTypeConfiguration<Domain.Entities.School.PreparationAttachment>
    {
        public void Configure(EntityTypeBuilder<PreparationAttachment> builder)
        {
            builder.ToTable("PreparationAttachments");

            // Primary Key
            builder.HasKey(la => la.Id);

            // Relationships
            builder.HasOne(la => la.Preparation)
                .WithMany(f => f.Attachments)
                .HasForeignKey(la => la.PreparationId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
