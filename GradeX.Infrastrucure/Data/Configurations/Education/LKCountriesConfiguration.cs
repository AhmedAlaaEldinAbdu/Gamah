
using GradeX.Domain.Entities.LookUps;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Education
{
    public class LKCountriesConfiguration : IEntityTypeConfiguration<LKCountries>
    {
        public void Configure(EntityTypeBuilder<LKCountries> builder)
        {
            builder.ToTable("LKCountries");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.ArabicName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(e => e.EnglishName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(e => e.CountryCode)
                .HasMaxLength(10);

            builder.Property(e => e.AreaCode)
                .HasMaxLength(10);

            builder.Property(e => e.flag)
                .HasMaxLength(500);

            builder.Property(e => e.IsSeed)
                .HasDefaultValue(false);

            // العلاقات One-to-Many
            builder.HasMany(e => e.AcademicSystemCountry)
                .WithOne(e => e.lKCountries)
                .HasForeignKey(e => e.LKCountryId)
                .OnDelete(DeleteBehavior.Cascade);

                builder.HasMany(e => e.Regions)
             .WithOne(e => e.LKCountry)
             .HasForeignKey(e => e.LKCountryId)
             .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(e => e.Leaves)
         .WithOne(e => e.LKCountry)
         .HasForeignKey(e => e.LKCountryId)
         .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(e => e.SchoolBranches)
                .WithOne() // ضع الـ Navigation Property هنا إذا كان موجوداً
                .HasForeignKey(e => e.LKCountryId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes للأداء
            builder.HasIndex(e => e.ArabicName);
            builder.HasIndex(e => e.EnglishName);
            builder.HasIndex(e => e.CountryCode);
        }
    }
}