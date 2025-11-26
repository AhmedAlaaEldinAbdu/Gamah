using GradeX.Domain.Entities.Teachers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Persistence.Configurations.Teachers
{
    public class TechnicalAppConfiguration : IEntityTypeConfiguration<TechnicalApp>
    {
        public void Configure(EntityTypeBuilder<TechnicalApp> builder)
        {
            // Table Name
            builder.ToTable("TechnicalApps");

            // Primary Key
            builder.HasKey(ta => ta.Id);

            // Relationship with TechnicalSkill
            builder.HasOne(ta => ta.TechnicalSkill)
                   .WithMany(ts => ts.TechnicalApps) // One TechnicalSkill -> Many TechnicalApp
                   .HasForeignKey(ta => ta.TechnicalSkillId)
                   .OnDelete(DeleteBehavior.SetNull); // Nullable FK

            // Properties
            builder.Property(ta => ta.Name)
                   .IsRequired()
                   .HasMaxLength(200);

            // Auditable fields are usually configured in BaseAuditableEntity
        }
    }
}
