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
            builder.HasOne(x => x.School)
                   .WithMany(x=>x.SchoolContracts) 
                   .HasForeignKey(x => x.SchoolId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Parent)
                   .WithMany(x=>x.SchoolContracts) 
                   .HasForeignKey(x => x.ParentId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Student)
                   .WithMany(x=>x.SchoolContracts) 
                   .HasForeignKey(x => x.StudentId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Invoice)
                   .WithMany(x=>x.SchoolContracts) 
                   .HasForeignKey(x => x.InvoiceId)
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

            builder.Property(x => x.NationalAddress)
                   .HasMaxLength(250);

            builder.Property(x => x.RepresentativeName)
                   .HasMaxLength(200);

            builder.Property(x => x.RepresentativePosition)
                   .HasMaxLength(200);

            builder.Property(x => x.RepresentativeDocument)
                   .HasMaxLength(500);
        }
    }
}