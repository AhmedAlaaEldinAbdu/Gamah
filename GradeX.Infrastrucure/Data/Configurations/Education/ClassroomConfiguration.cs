using GradeX.Domain.Entities.Education;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Persistence.Configurations.Education
{
    public class ClassroomConfiguration : IEntityTypeConfiguration<Classroom>
    {
        public void Configure(EntityTypeBuilder<Classroom> builder)
        {
            builder.ToTable("Classrooms");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(c => c.Alias)
                .HasMaxLength(100);

            builder.Property(c => c.StudentNumber)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(c => c.Note)
                .HasMaxLength(500);

          

            builder.Property(c => c.ImagePath)
                .HasMaxLength(500);

            // العلاقات
            builder.HasOne(c => c.AcademicSystem)
                .WithMany(c=>c.Classrooms)
                .HasForeignKey(c => c.AcademicSystemId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(c => c.SchoolBranches)
            .WithMany(c => c.Classrooms)
            .HasForeignKey(c => c.SchoolBrancheId)
            .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(c => c.Grade)
                .WithMany(c => c.Classrooms)
                .HasForeignKey(c => c.GradeId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
