using GradeX.Domain.Entities.School;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Persistence.Configurations.School
{
    public class FinancialDataConfiguration : IEntityTypeConfiguration<FinancialData>
    {
        public void Configure(EntityTypeBuilder<FinancialData> builder)
        {
            // Table Name
            builder.ToTable("FinancialData");

            // Primary Key
            builder.HasKey(fd => fd.Id);

            // Properties Configuration
            builder.Property(fd => fd.BankName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(fd => fd.IBAN)
                .IsRequired()
                .HasMaxLength(34);

            builder.Property(fd => fd.AccountNumber)
                .IsRequired()
                .HasMaxLength(50);

            // Relationships
            builder.HasOne(fd => fd.School)
                .WithOne(s => s.FinancialData)
                .HasForeignKey<FinancialData>(fd => fd.SchoolId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            builder.HasIndex(fd => fd.SchoolId)
                .IsUnique();
            builder.HasIndex(fd => fd.IBAN)
                .IsUnique();
            builder.HasIndex(fd => fd.AccountNumber);
        }
    }
}