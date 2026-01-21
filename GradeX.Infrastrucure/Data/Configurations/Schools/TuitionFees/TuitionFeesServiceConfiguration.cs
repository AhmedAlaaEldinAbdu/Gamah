

using GradeX.Domain.Entities.School;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Schools.TuitionFees
{
    public class TuitionFeesServiceConfiguration : IEntityTypeConfiguration<TuitionFeesService>
    {
        public void Configure(EntityTypeBuilder<TuitionFeesService> builder)
        {
            builder.ToTable("TuitionFeesServices");

            // Primary Key
            builder.HasKey(f => f.Id);

            builder.HasOne(la => la.TuitionFees)
               .WithMany(f => f.Services)
               .HasForeignKey(la => la.TuitionFeesId)
               .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
