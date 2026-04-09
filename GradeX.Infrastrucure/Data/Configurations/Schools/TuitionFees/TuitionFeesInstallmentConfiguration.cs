

using GradeX.Domain.Entities.School;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Schools.TuitionFees
{
    public class TuitionFeesInstallmentConfiguration : IEntityTypeConfiguration<Installment>
    {
        public void Configure(EntityTypeBuilder<Installment> builder)
        {
            builder.ToTable("Installments");

            // Primary Key
            builder.HasKey(f => f.Id);

            builder.HasOne(la => la.InstallmentPlan)
               .WithMany(f => f.Installments)
               .HasForeignKey(la => la.InstallmentPlanId)
               .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
