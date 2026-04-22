using GradeX.Domain.Entities.School;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Persistence.Configurations.School
{
    public class SchoolBranchesConfiguration : IEntityTypeConfiguration<SchoolBranches>
    {
        public void Configure(EntityTypeBuilder<SchoolBranches> builder)
        {
            // Table Name
            builder.ToTable("SchoolBranches");

            // Primary Key
            builder.HasKey(sb => sb.Id);

            // Properties Configuration
            builder.Property(sb => sb.City)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(sb => sb.Neighborhood)
                .HasMaxLength(100);

            builder.Property(sb => sb.Region)
                .HasMaxLength(100);

            builder.Property(sb => sb.Street)
                .HasMaxLength(200);

            builder.Property(sb => sb.buildingNumber)
                .HasMaxLength(20);

            builder.Property(sb => sb.ZipCode)
                .HasMaxLength(20);

            builder.Property(sb => sb.BuildingCount)
                .IsRequired();

            builder.Property(sb => sb.ClassCount)
                .IsRequired();

            builder.Property(sb => sb.SchoolSpace)
                .IsRequired()
                .HasColumnType("decimal(10,2)");

            builder.Property(sb => sb.Latitude)
                .HasColumnType("decimal(9,6)");

            builder.Property(sb => sb.Longitude)
                .HasColumnType("decimal(9,6)");

            // Relationships
            builder.HasOne(sb => sb.LKCountry)
                .WithMany(c => c.SchoolBranches)
                .HasForeignKey(sb => sb.LKCountryId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            builder.HasOne(sb => sb.School)
                .WithMany(s => s.SchoolBranches)
                .HasForeignKey(sb => sb.SchoolId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(sb => sb.Users)
                .WithOne(s => s.SchoolBranches)
                .HasForeignKey(sb => sb.SchoolBrancheId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(sb => sb.Books)
                .WithOne(s => s.SchoolBranches)
                .HasForeignKey(sb => sb.SchoolBranchesId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasMany(sb => sb.Lessons)
                .WithOne(s => s.SchoolBranches)
                .HasForeignKey(sb => sb.SchoolBranchesId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasMany(sb => sb.RegistrationAdvertisements)
                .WithOne(s => s.SchoolBranches)
                .HasForeignKey(sb => sb.SchoolBranchesId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(s => s.SchoolAttacments)
                .WithOne(la => la.SchoolBranches)
                .HasForeignKey(la => la.SchoolBranchesId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(sb => sb.RegistrationAnouncement)
                .WithOne(s => s.SchoolBranches)
                .HasForeignKey(sb => sb.schoolBranchId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            builder.HasIndex(sb => sb.SchoolId);
            builder.HasIndex(sb => sb.LKCountryId);
            builder.HasIndex(sb => sb.City);
            builder.HasIndex(sb => new { sb.Latitude, sb.Longitude });
        }
    }
}