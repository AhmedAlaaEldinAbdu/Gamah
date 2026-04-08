
using GradeX.Domain.Entities.School.Invoice;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Schools.Invoice
{
    public class InvoiceItemConfiguration : IEntityTypeConfiguration<InvoiceItem>
    {
        public void Configure(EntityTypeBuilder<InvoiceItem> builder)
        {
            builder.ToTable("InvoiceItems");

            // Primary Key
            builder.HasKey(la => la.Id);

            // Relationships
            builder.HasOne(la => la.Invoice)
                .WithMany(t => t.Items)
                .HasForeignKey(la => la.InvoiceId)
                .OnDelete(DeleteBehavior.Restrict);


        }
    }
}
