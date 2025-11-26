using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.JobAdvertisement
{
    internal class JobAdvertisementConfigration : IEntityTypeConfiguration<Domain.Entities.School.JobAdvertisement>
    {
        public void Configure(EntityTypeBuilder<Domain.Entities.School.JobAdvertisement> builder)
        {
            // Table name (optional)
            builder.ToTable("JobAdvertisements");

            // Primary Key
            builder.HasKey(x => x.Id);

            // Required fields
            builder.Property(x => x.QualificationType)
                .IsRequired();

            builder.Property(x => x.TeacherGender)
                .IsRequired();

            builder.Property(x => x.WorkShedule)
                .IsRequired();

            builder.Property(x => x.AdvertisementStartDate)
                .IsRequired();

            builder.Property(x => x.AdvertisementEndDate)
                .IsRequired();

            // One-to-Many → Material
            builder.HasOne(x => x.Material)
                .WithMany()
                .HasForeignKey(x => x.MaterialId)
                .OnDelete(DeleteBehavior.Restrict);

            // LKAdministrativePosition
            builder.HasOne(x => x.LKAdministrativePosition)
                    .WithMany(p => p.JobAdvertisements)
                    .HasForeignKey(x => x.LKAdministrativePositionId)
                    .OnDelete(DeleteBehavior.Restrict);

            // Teacher Level
            builder.HasOne(x => x.LKTeacherLevel)
                   .WithMany(p => p.JobAdvertisements)
                   .HasForeignKey(x => x.LKTeacherLevelId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.SchoolBranches)
                .WithMany(p => p.JobAdvertisement)
                .HasForeignKey(x => x.SchoolBranchesId)
                .OnDelete(DeleteBehavior.Restrict);
            // Optional text fields
            builder.Property(x => x.JobDescription).HasMaxLength(2000);
            builder.Property(x => x.JobResponsibilities).HasMaxLength(2000);
            builder.Property(x => x.TechnicalSkills).HasMaxLength(1000);
            builder.Property(x => x.PersonalSkills).HasMaxLength(1000);
        }
    }
}