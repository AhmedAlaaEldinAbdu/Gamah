using GradeX.Domain.Entities.Books;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Persistence.Configurations.Books
{
    public class BookGradeConfiguration : IEntityTypeConfiguration<BookGrade>
    {
        public void Configure(EntityTypeBuilder<BookGrade> builder)
        {
            builder.ToTable("BookGrades");

            builder.HasKey(bg => bg.Id);

            builder.Property(bg => bg.Number)
                .IsRequired();

            builder.Property(bg => bg.PackageType)
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(bg => bg.priceView)
                .HasMaxLength(20)
                .IsRequired();

            // العلاقة مع Grade
            builder.HasOne(bg => bg.Grade)
                .WithMany(bg=>bg.BookGrades)
                .HasForeignKey(bg => bg.GradeId)
                .OnDelete(DeleteBehavior.Restrict);

            // العلاقة مع Material
            builder.HasOne(bg => bg.Material)
                .WithMany(bg => bg.BookGrades)
                .HasForeignKey(bg => bg.MaterialId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
