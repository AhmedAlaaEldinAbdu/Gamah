

using GradeX.Domain.Common;
using GradeX.Domain.Entities.Education;
using GradeX.Domain.Entities.Parents;
using GradeX.Domain.Entities.School;
using GradeX.Domain.Entities.Students;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Students.StudentHomework
{
    public class StudentHomeworkConfiguration : IEntityTypeConfiguration<Domain.Entities.Students.StudentHomework.StudentHomework>
    {
        public void Configure(EntityTypeBuilder<Domain.Entities.Students.StudentHomework.StudentHomework> builder)
        {
            // Table Name
            builder.ToTable("StudentHomeworks");

            // Primary Key
            builder.HasKey(x => x.Id);

            // =========================
            // Relationships
            // =========================

            // Student
            builder.HasOne(x => x.Student)
                   .WithMany(x => x.StudentHomeworks)
                   .HasForeignKey(x => x.StudentId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.SchoolBranches)
                  .WithMany(x => x.StudentHomeworks)
                  .HasForeignKey(x => x.SchoolBrancheId)
                  .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(x => x.Material)
                  .WithMany(x => x.StudentHomeworks)
                  .HasForeignKey(x => x.Material)
                  .OnDelete(DeleteBehavior.SetNull);

        }
    }
    }
