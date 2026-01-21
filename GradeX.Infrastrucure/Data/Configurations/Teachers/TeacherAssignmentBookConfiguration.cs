using GradeX.Domain.Entities.Teachers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Persistence.Configurations.Teachers
{
    public class TeacherAssignmentBookConfiguration : IEntityTypeConfiguration<TeacherAssignmentBook>
    {
        public void Configure(EntityTypeBuilder<TeacherAssignmentBook> builder)
        {
            // اسم الجدول
            builder.ToTable("TeacherAssignmentBooks");

            // المفتاح الأساسي
            builder.HasKey(x => x.Id);

            // العلاقة مع TeacherAssignment (Many-to-One)
            builder.HasOne(x => x.TeacherAssignment)
                .WithMany(x => x.Books)
                .HasForeignKey(x => x.TeacherAssignmentId)
                .OnDelete(DeleteBehavior.Cascade);

            // العلاقة مع Book (Many-to-One)
            builder.HasOne(x => x.Book)
                .WithMany()
                .HasForeignKey(x => x.BookId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
