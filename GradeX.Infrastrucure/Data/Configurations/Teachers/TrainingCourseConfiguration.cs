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
    public class TrainingCourseConfiguration
    {
        public void Configure(EntityTypeBuilder<TrainingCourse> builder)
        {
            // Table Name
            builder.ToTable("TrainingCourses");

            // Primary Key
            builder.HasKey(tc => tc.Id);

            // Relationship with Teacher
            builder.HasOne(tc => tc.Teacher)
                   .WithMany(t => t.TrainingCourses)
                   .HasForeignKey(tc => tc.TeacherId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Properties
            builder.Property(tc => tc.Name)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(tc => tc.ProviderName)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(tc => tc.StartDate)
                   .IsRequired();

            builder.Property(tc => tc.EndDate)
                   .IsRequired();

            builder.Property(tc => tc.CertificateImage)
                   .HasMaxLength(500);

            // Auditable fields are usually configured in BaseAuditableEntity
        }
    }
}

