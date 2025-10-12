using GradeX.Domain.Entities.School;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Persistence.Configurations.School
{
    public class FacilitiesConfiguration : IEntityTypeConfiguration<Facilities>
    {
        public void Configure(EntityTypeBuilder<Facilities> builder)
        {
            // Table Name
            builder.ToTable("Facilities");

            // Primary Key
            builder.HasKey(f => f.Id);

            // Properties Configuration
            builder.Property(f => f.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(f => f.Description)
                .HasMaxLength(500);

            builder.Property(f => f.ImageUrl)
                .HasMaxLength(500);

            // Relationships
            builder.HasOne(f => f.School)
                .WithMany(s => s.Facilities)
                .HasForeignKey(f => f.SchoolId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            builder.HasIndex(f => f.SchoolId);
            builder.HasIndex(f => f.Name);
        }
    }
}