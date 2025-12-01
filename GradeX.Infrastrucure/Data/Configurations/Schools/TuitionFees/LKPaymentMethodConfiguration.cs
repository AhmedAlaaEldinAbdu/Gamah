using GradeX.Domain.Entities.LookUps;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Schools.TuitionFees
{
    public class LKPaymentMethodConfiguration : IEntityTypeConfiguration<LKPaymentMethod>
    {
        public void Configure(EntityTypeBuilder<LKPaymentMethod> builder)
        {
            builder.ToTable("LKPaymentMethods");

            // Primary Key
            builder.HasKey(f => f.Id);

            builder.Property(e => e.ArabicName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(e => e.EnglishName)
                .IsRequired()
                .HasMaxLength(100);
        }
    }
}
