

using GradeX.Domain.Entities.School;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Schools.TuitionFees
{
    public class TuitionFeesInstallmentConfiguration : IEntityTypeConfiguration<TuitionFeesInstallment>
    {
        public void Configure(EntityTypeBuilder<TuitionFeesInstallment> builder)
        {
            builder.ToTable("TuitionFeesInstallments");

            // Primary Key
            builder.HasKey(f => f.Id);

            builder.HasOne(la => la.TuitionFees)
               .WithMany(f => f.Installments)
               .HasForeignKey(la => la.TuitionFeesId)
               .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
