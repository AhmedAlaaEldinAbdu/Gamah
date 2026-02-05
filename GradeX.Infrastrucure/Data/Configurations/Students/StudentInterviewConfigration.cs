using GradeX.Domain.Entities.Students;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Students
{
    public class StudentInterviewConfigration : IEntityTypeConfiguration<StudentInterview>
    {
        public void Configure(EntityTypeBuilder<StudentInterview> builder)
        {
            builder.ToTable("StudentInterviews");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.NameAr)
                   .HasMaxLength(250);

            builder.Property(x => x.NameEn)
                   .HasMaxLength(250);

            builder.Property(x => x.InterviewDate)
                   .IsRequired();

            builder.Property(x => x.StartTime)
                   .IsRequired();

            builder.Property(x => x.EndTime)
                   .IsRequired(false);

            // علاقة الفرع
            builder.HasOne(x => x.SchoolBranches)
                   .WithMany(x=>x.StudentInterviews) 
                   .HasForeignKey(x => x.SchoolBranchesId)
                   .OnDelete(DeleteBehavior.Restrict);

            // علاقة الطالب
            builder.HasOne(x => x.Student)
                   .WithMany(x => x.StudentInterviews) 
                   .HasForeignKey(x => x.StudentId)
                   .OnDelete(DeleteBehavior.Restrict);

            // علاقة المشرف (Teacher)
            builder.HasOne(x => x.Supervisor)
                   .WithMany(x => x.StudentInterviews) 
                   .HasForeignKey(x => x.SupervisorId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Indexes مفيدة جدا
            builder.HasIndex(x => x.StudentId);
            builder.HasIndex(x => x.SupervisorId);
            builder.HasIndex(x => x.SchoolBranchesId);
            builder.HasIndex(x => x.InterviewDate);

        }
    }
}
