

using GradeX.Domain.Entities.Students;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Students
{
    public class StudentApplicationBookConfiguration
                   : IEntityTypeConfiguration<StudentApplicationBook>
    {
        public void Configure(EntityTypeBuilder<StudentApplicationBook> builder)
        {
            // Table
            builder.ToTable("StudentApplicationBooks");

            // Primary Key
            builder.HasKey(x => x.Id);

            // =========================
            // Relationships
            // =========================

            // StudentApplication (Many Offers -> One Application)
            builder.HasOne(x => x.StudentApplication)
                   .WithMany(x => x.StudentApplicationBooks)
                   .HasForeignKey(x => x.StudentApplicationId)
                   .OnDelete(DeleteBehavior.Cascade);

            // TuitionFeesPaidService
            builder.HasOne(x => x.Book)
                   .WithMany(x => x.StudentApplicationBooks)
                   .HasForeignKey(x => x.BookId)
                   .OnDelete(DeleteBehavior.Restrict);
            // =========================
            // Indexes (Recommended)
            // =========================

            builder.HasIndex(x => new
            {
                x.StudentApplicationId,
                x.BookId
            }).IsUnique();
        }
    }
}
