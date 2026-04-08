

using GradeX.Domain.Entities.School.Invoice;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Schools.Invoice
{
    public class InvoicePaymentConfiguration : IEntityTypeConfiguration<Domain.Entities.School.Invoice.InvoicePayment>
    {
        public void Configure(EntityTypeBuilder<InvoicePayment> builder)
        {
            builder.ToTable("InvoicePayments");

            // Primary Key
            builder.HasKey(la => la.Id);

            // Relationships
            builder.HasOne(la => la.Invoice)
                .WithMany(t => t.Payments)
                .HasForeignKey(la => la.InvoiceId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(la => la.PaymentMethod)
                .WithMany(t => t.InVoicePayments)
                .HasForeignKey(la => la.PaymentMethodId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
