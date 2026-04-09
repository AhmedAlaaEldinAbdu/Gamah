

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Schools.Invoice
{
    public class InvoiceConfiguration : IEntityTypeConfiguration<Domain.Entities.School.Invoice.Invoice>
    {
        public void Configure(EntityTypeBuilder<Domain.Entities.School.Invoice.Invoice> builder)
        {
            builder.ToTable("Invoices");

            // Primary Key
            builder.HasKey(la => la.Id);

            builder.HasOne(la => la.Student)
                 .WithMany(s => s.Invoices)
                 .HasForeignKey(la => la.StudentId)
                 .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(la => la.Customer)
                .WithMany(s => s.Invoices)
                .HasForeignKey(la => la.CustomerId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(la => la.SchoolBranch)
                .WithMany(t => t.Invoices)
                .HasForeignKey(la => la.SchoolBranchId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(la => la.PaymentMethod)
                .WithMany(s => s.Invoices)
                .HasForeignKey(la => la.PaymentMethodId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(la => la.Installment)
            .WithMany(s => s.Invoices)
            .HasForeignKey(la => la.InstallmentId)
            .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(la => la.InstallmentPlan)
            .WithMany(s => s.Invoices)
            .HasForeignKey(la => la.InstallmentPlanId)
            .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(la => la.Grade)
            .WithMany(s => s.Invoices)
            .HasForeignKey(la => la.GradeId)
            .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
