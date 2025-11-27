using GradeX.Domain.Entities.Teachers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Persistence.Configurations.Teachers
{
    public class TeacherAssignmentClassroomConfiguration : IEntityTypeConfiguration<TeacherAssignmentClassroom>
    {
        public void Configure(EntityTypeBuilder<TeacherAssignmentClassroom> builder)
        {
            // اسم الجدول
            builder.ToTable("TeacherAssignmentClassrooms");

            // المفتاح الأساسي
            builder.HasKey(x => x.Id);

            // العلاقة مع TeacherAssignment (Many-to-One)
            builder.HasOne(x => x.TeacherAssignment)
                .WithMany(x => x.Classrooms)
                .HasForeignKey(x => x.TeacherAssignmentId)
                .OnDelete(DeleteBehavior.Cascade);

            // العلاقة مع Classroom (Many-to-One)
            builder.HasOne(x => x.Classroom)
                .WithMany()   // classroom doesn’t need collection navigation
                .HasForeignKey(x => x.ClassroomId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
