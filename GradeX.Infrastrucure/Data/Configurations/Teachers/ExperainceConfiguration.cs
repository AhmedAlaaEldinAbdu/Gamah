using GradeX.Domain.Entities.Teachers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Persistence.Configurations.Teachers
{
    public class ExperainceConfiguration : IEntityTypeConfiguration<Experaince>
    {
        public void Configure(EntityTypeBuilder<Experaince> builder)
        {
            // Table Name
            builder.ToTable("Experainces");

            // Primary Key
            builder.HasKey(e => e.Id);

            // Relationship with Teacher
            builder.HasOne(e => e.Teacher)
                   .WithMany(t => t.Experainces)
                   .HasForeignKey(e => e.TeacherId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(e => e.AcademicSubSystem)
             .WithMany(t => t.Experainces)
             .HasForeignKey(e => e.AcademicSubSystemId)
             .OnDelete(DeleteBehavior.Cascade);

            // Relationship with LKTeacherLevel
            builder.HasOne(e => e.LKTeacherLevel)
                   .WithMany(t => t.Experainces)
                   .HasForeignKey(e => e.LKTeacherLevelId)
                   .OnDelete(DeleteBehavior.SetNull);

            // Relationship with ExperainceStages
            builder.HasMany(e => e.ExperainceStages)
                   .WithOne(es => es.Experaince)
                   .HasForeignKey(es => es.ExperainceId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Relationship with ExperainceAttachments
            builder.HasMany(e => e.ExperainceAttachments)
                   .WithOne(ea => ea.Experaince)
                   .HasForeignKey(ea => ea.ExperainceId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Properties
            builder.Property(e => e.SchoolName)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(e => e.StartDate)
                   .IsRequired();

            builder.Property(e => e.EndDate);

            builder.Property(e => e.IsPresent)
                   .IsRequired();

            // Auditable fields موجودة في BaseAuditableEntity
        }
    }
}
