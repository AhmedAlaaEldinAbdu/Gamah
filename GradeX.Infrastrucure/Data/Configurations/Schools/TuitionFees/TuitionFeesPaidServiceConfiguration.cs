

using GradeX.Domain.Entities.School;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Schools.TuitionFees
{
    public class TuitionFeesPaidServiceConfiguration : IEntityTypeConfiguration<TuitionFeesPaidService>
    {
        public void Configure(EntityTypeBuilder<TuitionFeesPaidService> builder)
        {
            builder.ToTable("TuitionFeesPaidServices");

            // Primary Key
            builder.HasKey(f => f.Id);

            builder.HasOne(la => la.TuitionFees)
               .WithMany(f => f.PaidServices)
               .HasForeignKey(la => la.TuitionFeesId)
               .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
