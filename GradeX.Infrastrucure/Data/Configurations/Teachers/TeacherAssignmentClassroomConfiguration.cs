using GradeX.Domain.Entities.Teachers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Persistence.Configurations.Teachers
{
    public class TeacherAssignmentClassroomConfiguration : IEntityTypeConfiguration<TeacherAssignmentClassroom>
    {
        public void Configure(EntityTypeBuilder<TeacherAssignmentClassroom> builder)
        {
            builder.ToTable("TeacherAssignmentClassrooms");

            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.TeacherAssignment)
                .WithMany(x => x.Classrooms)
                .HasForeignKey(x => x.TeacherAssignmentId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Classroom)
                .WithMany()   
                .HasForeignKey(x => x.ClassroomId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
