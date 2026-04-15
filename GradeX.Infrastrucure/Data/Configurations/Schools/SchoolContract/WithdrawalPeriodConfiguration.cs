using GradeX.Domain.Entities.School.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Persistence.Configurations
{
    public class WithdrawalPeriodConfiguration : IEntityTypeConfiguration<WithdrawalPeriod>
    {
        public void Configure(EntityTypeBuilder<WithdrawalPeriod> builder)
        {
            builder.ToTable("WithdrawalPeriods");

            builder.HasKey(x => x.Id);

            // Properties
            builder.Property(x => x.Semester)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(x => x.WithdrawalPeriodText)
                   .IsRequired()
                   .HasMaxLength(500);

            builder.Property(x => x.AdminFeeDiscountPercentage)
                   .HasColumnType("decimal(5,2)");

            builder.Property(x => x.TotalFees)
                   .HasColumnType("decimal(18,2)");

            builder.Property(x => x.WithdrawalTime)
                   .IsRequired()
                   .HasConversion<int>();

            builder.HasIndex(x => new { x.SchoolContractId, x.Semester, x.WithdrawalTime })
                .IsUnique();
        }
    }
}