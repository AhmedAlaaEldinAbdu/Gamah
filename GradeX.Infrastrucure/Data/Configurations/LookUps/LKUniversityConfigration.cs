using GradeX.Domain.Entities.LookUps;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.LookUps
{
    public class LKUniversityConfigration : IEntityTypeConfiguration<LKUniversity>
    {
        public void Configure(EntityTypeBuilder<LKUniversity> builder)
        {
            builder.ToTable("LKUniversities");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.ArabicName)
                   .IsRequired()
                   .HasMaxLength(250);

            builder.Property(x => x.EnglishName)
                   .IsRequired()
                   .HasMaxLength(250);

            builder.Property(x => x.CoutryCode)
                   .IsRequired()
                   .HasMaxLength(5);

            builder.HasIndex(x => x.CoutryCode);

            builder.HasOne(x => x.Country)
                   .WithMany(c => c.LKUniversity) 
                   .HasForeignKey(x => x.CountryId)
                   .OnDelete(DeleteBehavior.Restrict);

            //University Type
            builder.Property(x => x.UniversityType)
                   .IsRequired()
                   .HasConversion<int>();

            //Indexes
            builder.HasIndex(x => new { x.CoutryCode, x.EnglishName })
                   .IsUnique(false);
        }
    }
}
