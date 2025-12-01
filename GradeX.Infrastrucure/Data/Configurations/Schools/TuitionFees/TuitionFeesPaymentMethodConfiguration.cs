

using GradeX.Domain.Entities.School;
using GradeX.Domain.Entities.LookUps;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Schools.TuitionFees
{
    public class TuitionFeesPaymentMethodConfiguration : IEntityTypeConfiguration<TuitionFeesPaymentMethod>
    {
        public void Configure(EntityTypeBuilder<TuitionFeesPaymentMethod> builder)
        {
            builder.ToTable("TuitionFeesPaymentMethods");

            // Primary Key
            builder.HasKey(f => f.Id);

            builder.HasOne(la => la.TuitionFees)
               .WithMany(f => f.TuitionFeesPaymentMethods)
               .HasForeignKey(la => la.TuitionFeesId)
               .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(la => la.PaymentMethod)
            .WithMany(f => f.TuitionFeesPaymentMethods)
            .HasForeignKey(la => la.PaymentMethodId)
            .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
