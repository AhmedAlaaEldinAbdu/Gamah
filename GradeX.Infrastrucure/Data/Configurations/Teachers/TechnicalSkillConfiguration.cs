using GradeX.Domain.Entities.Teachers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Persistence.Configurations.Teachers
{
    public class TechnicalSkillConfiguration : IEntityTypeConfiguration<TechnicalSkill>
    {
        public void Configure(EntityTypeBuilder<TechnicalSkill> builder)
        {
            // Table Name
            builder.ToTable("TechnicalSkills");

            // Primary Key
            builder.HasKey(ts => ts.Id);

            builder.HasOne(ts => ts.Teacher)
             .WithOne(t => t.TechnicalSkill)
             .HasForeignKey<TechnicalSkill>(ts => ts.TeacherId)
             .OnDelete(DeleteBehavior.Cascade);


            // Relationship with LKLevel (Language Level)
            builder.HasOne(ts => ts.LKLanguageLevel)
                   .WithMany()
                   .HasForeignKey(ts => ts.LKLanguageLevelId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(ts => ts.TechnicalApps)
                   .WithOne(ta => ta.TechnicalSkill) 
                   .HasForeignKey(ta => ta.TechnicalSkillId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Auditable fields are usually configured in BaseAuditableEntity
        }
    }
}
