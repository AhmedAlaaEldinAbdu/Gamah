using GradeX.Domain.Entities.Teachers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Persistence.Configurations.Teachers
{
    public class TeacherAssignmentConfiguration : IEntityTypeConfiguration<TeacherAssignment>
    {
        public void Configure(EntityTypeBuilder<TeacherAssignment> builder)
        {
            // اسم الجدول
            builder.ToTable("TeacherAssignments");

            // المفتاح الأساسي
            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.SchoolBranches)
            .WithMany(t => t.TeacherAssignments)
            .HasForeignKey(x => x.SchoolBranchesId)
            .OnDelete(DeleteBehavior.Restrict);
            // العلاقة مع Teacher (One Teacher -> Many Assignments)
            builder.HasOne(x => x.Teacher)
                .WithMany(t => t.TeacherAssignments)
                .HasForeignKey(x => x.TeacherId)
                .OnDelete(DeleteBehavior.Restrict);

            // العلاقة مع Grade (One Grade -> Many Assignments)
            builder.HasOne(x => x.Grade)
                .WithMany(t => t.TeacherAssignments)
                .HasForeignKey(x => x.GradeId)
                .OnDelete(DeleteBehavior.Restrict);

            // العلاقة مع جدول ربط الفصول
            builder.HasMany(x => x.Classrooms)
                .WithOne(x => x.TeacherAssignment)
                .HasForeignKey(x => x.TeacherAssignmentId)
                .OnDelete(DeleteBehavior.Cascade);

            // العلاقة مع جدول ربط الكتب
            builder.HasMany(x => x.Books)
                .WithOne(x => x.TeacherAssignment)
                .HasForeignKey(x => x.TeacherAssignmentId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
