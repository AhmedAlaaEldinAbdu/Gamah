using GradeX.Domain.Entities.School;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Schools
{
    public class SchoolApplicationFeatureConfigration : IEntityTypeConfiguration<SchoolApplicationFeature>
    {
        public void Configure(EntityTypeBuilder<SchoolApplicationFeature> builder)
        {
            // Table Name
            builder.ToTable("SchoolApplicationFeatures");


            // Relationships
            builder.HasOne(saf => saf.School)
                   .WithMany(s => s.SchoolApplicationFeatures)
                   .HasForeignKey(saf => saf.SchoolId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(saf => saf.LKApplicationFeature)
                   .WithMany() 
                   .HasForeignKey(saf => saf.LKApplicationFeatureId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            builder.HasIndex(saf => saf.SchoolId);
            builder.HasIndex(saf => saf.LKApplicationFeatureId);
        }
    }
}