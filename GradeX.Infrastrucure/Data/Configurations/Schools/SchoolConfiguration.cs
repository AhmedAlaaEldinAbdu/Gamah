using GradeX.Domain.Entities.School;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Persistence.Configurations.Schools
{
    public class SchoolConfiguration : IEntityTypeConfiguration<Domain.Entities.School.School>
    {
        public void Configure(EntityTypeBuilder<Domain.Entities.School.School> builder)
        {
            // Table Name
            builder.ToTable("Schools");

            // Primary Key
            builder.HasKey(s => s.Id);

            // Properties Configuration
            builder.Property(s => s.NameAr)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(s => s.NameEn)
                .HasMaxLength(200);

            builder.Property(s => s.FoundingDate)
                .IsRequired();

            builder.Property(s => s.Description)
                .HasMaxLength(1000);

            builder.Property(s => s.Services)
                .HasMaxLength(500);

            builder.Property(s => s.NumberOfStudents)
                .HasMaxLength(50);

            builder.Property(s => s.NumberOfTeachers)
                .HasMaxLength(50);

            builder.Property(s => s.Email)
                .HasMaxLength(100);

            builder.Property(x => x.TaxNumber)
                   .HasMaxLength(100);

            builder.Property(s => s.WebSite)
                .HasMaxLength(200);

            builder.Property(s => s.PhoneNumber)
                .HasMaxLength(20);

            builder.Property(s => s.LandlineNumber)
                .HasMaxLength(20);

            builder.Property(s => s.CommunicationOfficer)
                .HasMaxLength(100);

            //// Relationships
            //builder.HasMany(s => s.AcademicSystemSchools)
            //    .WithMany()
            //    .HasForeignKey(s => s.AcademicSystemId)
            //    .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(s => s.SchoolApplicationFeatures)
               .WithOne(saf => saf.School)
               .HasForeignKey(saf => saf.SchoolId)
               .OnDelete(DeleteBehavior.Restrict);


            builder.HasOne(s => s.FinancialData)
                .WithOne(fd => fd.School)
                .HasForeignKey<FinancialData>(fd => fd.SchoolId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(s => s.LicensesAttachments)
                .WithOne(la => la.School)
                .HasForeignKey(la => la.SchoolId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(s => s.SchoolBranches)
                .WithOne(sb => sb.School)
                .HasForeignKey(sb => sb.SchoolId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(s => s.Facilities)
                .WithOne(f => f.School)
                .HasForeignKey(f => f.SchoolId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(s => s.SchoolUpdateRequest)
               .WithOne(r => r.School)
               .HasForeignKey<SchoolUpdateRequest>(r => r.SchoolId)
               .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(s => s.SchoolStages)
                .WithOne(ss => ss.School)
                .HasForeignKey(ss => ss.SchoolId)
                .OnDelete(DeleteBehavior.Cascade);


            // Indexes
            builder.HasIndex(s => s.NameAr);
            builder.HasIndex(s => s.NameEn);
            //builder.HasIndex(s => s.AcademicSystemId);
            builder.HasIndex(s => s.Email);
            builder.HasIndex(s => s.SchoolStatus);
        }
    }
}