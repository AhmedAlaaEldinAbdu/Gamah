using GradeX.Domain.Entities.Parents;
using GradeX.Domain.Entities.Teachers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Infrastructure.Data.Configurations.Teachers
{
    public class TeacherConfiguration : IEntityTypeConfiguration<Teacher>
    {
        public void Configure(EntityTypeBuilder<Teacher> builder)
        {
            // Table Name
            builder.ToTable("Teachers");

            // Primary Key
            builder.HasKey(t => t.Id);

            // Relationships

            builder.HasOne(t => t.User)
                .WithMany()
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(t => t.SchoolBranches)
                .WithMany()
                .HasForeignKey(t => t.SchoolBrancheId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(t => t.Nationality)
                .WithMany()
                .HasForeignKey(t => t.NationalityId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(t => t.LKAdministrativePosition)
                .WithMany()
                .HasForeignKey(t => t.LKAdministrativePositionId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(t => t.LKTeacherLevel)
                .WithMany()
                .HasForeignKey(t => t.LKTeacherLevelId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(t => t.TechnicalSkill)
                .WithMany()
                .HasForeignKey(t => t.TechnicalSkillId)
                .OnDelete(DeleteBehavior.SetNull);

            // Collections
            builder.HasMany(t => t.TeacherMaterials)
                .WithOne()
                .HasForeignKey(tm => tm.TeacherId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(t => t.LKQualification)
                   .WithOne(lk => lk.Teacher) // لو عندك navigation property
                   .HasForeignKey(lk => lk.TeacherId)
                   .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(t => t.SchoolBranches)
               .WithMany(sb => sb.Teachers)
               .HasForeignKey(t => t.SchoolBrancheId)
               .OnDelete(DeleteBehavior.Cascade);


            builder.HasMany(t => t.Experainces)
                .WithOne()
                .HasForeignKey(e => e.TeacherId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(t => t.TeacherLanguages)
                .WithOne()
                .HasForeignKey(tl => tl.TeacherId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(t => t.TrainingCourses)
                .WithOne()
                .HasForeignKey(tc => tc.TeacherId)
                .OnDelete(DeleteBehavior.Cascade);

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
                .HasConversion<int>(); // Enum to int

            builder.Property(t => t.Job)
                .HasConversion<int>(); // Enum to int

            // Auditable fields are usually configured in BaseAuditableEntity
        }
    }
}