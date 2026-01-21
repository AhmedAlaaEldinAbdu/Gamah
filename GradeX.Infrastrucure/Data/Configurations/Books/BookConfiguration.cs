using GradeX.Domain.Entities.Books;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Persistence.Configurations.Books
{
    public class BookConfiguration : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.ToTable("Books");

            builder.HasKey(b => b.Id);

            builder.Property(b => b.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(b => b.Code)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(b => b.Price)
                .HasColumnType("decimal(18,2)");

            builder.Property(b => b.FileName)
                .HasMaxLength(255);

            builder.Property(b => b.FilePath)
                .HasMaxLength(500);

            builder.Property(b => b.TotalQuantity)
                .IsRequired();

            builder.Property(b => b.SoldQuantity)
                .IsRequired();

            // العلاقة مع BookGrade
            builder.HasOne(b => b.BookGrade)
                .WithMany(bg => bg.Books)
                .HasForeignKey(b => b.BookGradeId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
