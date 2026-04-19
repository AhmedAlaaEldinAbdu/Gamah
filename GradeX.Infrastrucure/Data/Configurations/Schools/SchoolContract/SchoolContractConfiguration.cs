using GradeX.Domain.Entities.School.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Persistence.Configurations
{
    public class SchoolContractConfiguration : IEntityTypeConfiguration<SchoolContract>
    {
        public void Configure(EntityTypeBuilder<SchoolContract> builder)
        {
            builder.ToTable("SchoolContracts");

            builder.HasKey(x => x.Id);

            // Relations

            builder.HasOne(t => t.Nationality)
                .WithMany(t => t.SchoolContracts)
                .HasForeignKey(t => t.NationalityId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.SchoolBranches)
                   .WithMany(x=>x.SchoolContracts) 
                   .HasForeignKey(x => x.SchoolBranchesId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(x => x.WithdrawalPeriods)
                   .WithOne(x => x.SchoolContract)
                   .HasForeignKey(x => x.SchoolContractId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Properties
            builder.Property(x => x.CommercialRegister)
                   .HasMaxLength(100);

            builder.Property(x => x.TaxNumber)
                   .HasMaxLength(100);

            builder.Property(x => x.AdministrativeFees)
                   .HasColumnType("decimal(18,2)");

            builder.Property(x => x.ValueAddedtax)
                   .HasColumnType("decimal(18,2)");

            builder.Property(x => x.RepresentativePosition)
                   .HasMaxLength(200);

            builder.Property(x => x.RepresentativeDocument)
                   .HasMaxLength(500);

            builder.Property(x => x.MobileNumber)
               .HasMaxLength(20);

            builder.Property(x => x.PhoneNumber)
                   .HasMaxLength(20);

            builder.Property(x => x.Email)
                   .HasMaxLength(256);

            builder.Property(x => x.Description)
               .HasConversion<int>();

            builder.Property(x => x.IdentityType)
               .HasConversion<int>();
        }
    }
}