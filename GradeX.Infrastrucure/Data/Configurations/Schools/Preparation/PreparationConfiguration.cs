

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Schools.Preparation
{
    public class PreparationConfiguration : IEntityTypeConfiguration<Domain.Entities.School.Preparation>
    {
        public void Configure(EntityTypeBuilder<Domain.Entities.School.Preparation> builder)
        {
            builder.ToTable("Preparations");

            // Primary Key
            builder.HasKey(la => la.Id);

            // Relationships
            builder.HasOne(la => la.LKSchoolStage)
                .WithMany(f => f.Preparations)
                .HasForeignKey(la => la.LKSchoolStageId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(la => la.Material)
               .WithMany(f => f.Preparations)
               .HasForeignKey(la => la.MaterialId)
               .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(la => la.Book)
               .WithMany(f => f.Preparations)
               .HasForeignKey(la => la.BookId)
               .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(la => la.SchoolBranche)
                .WithMany(f => f.Preparations)
                .HasForeignKey(la => la.SchoolBrancheId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
