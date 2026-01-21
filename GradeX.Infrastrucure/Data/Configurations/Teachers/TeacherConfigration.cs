using GradeX.Domain.Entities.Teachers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Teachers
{
    public class TeacherConfiguration : IEntityTypeConfiguration<Teacher>
    {
        public void Configure(EntityTypeBuilder<Teacher> builder)
        {
            builder.ToTable("Teachers");

            builder.HasKey(t => t.Id);

            // Relationships

            builder.HasOne(t => t.User)
                .WithMany()
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(t => t.SchoolBranches)
                .WithMany(t => t.Teachers)
                .HasForeignKey(t => t.SchoolBrancheId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(t => t.Nationality)
                .WithMany(t => t.Teachers)
                .HasForeignKey(t => t.NationalityId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(t => t.LKAdministrativePosition)
                .WithMany(t => t.Teachers)
                .HasForeignKey(t => t.LKAdministrativePositionId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(t => t.LKTeacherLevel)
                .WithMany(t => t.Teachers)
                .HasForeignKey(t => t.LKTeacherLevelId)
                .OnDelete(DeleteBehavior.NoAction);

            // Properties configuration
            builder.Property(t => t.IdentityNumber)
                .HasMaxLength(50);

            builder.Property(t => t.DraivingLicenseNumber)
                .HasMaxLength(50);

            builder.Property(t => t.Indrodaction)
                .HasMaxLength(1000);

            builder.Property(t => t.ResumeFile)
                .HasMaxLength(500);

            builder.Property(t => t.IntroVideo)
                .HasMaxLength(500);

            builder.Property(t => t.BerthDate)
                .IsRequired();

            builder.Property(t => t.SocialStatus)
                .HasConversion<int>(); // Enum to int

            builder.Property(t => t.IdentityType)
                .HasConversion<int>();

            builder.Property(t => t.Job)
                .HasConversion<int>();

        }
    }
}