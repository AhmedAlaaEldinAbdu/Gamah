using GradeX.Domain.Entities.School;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Persistence.Configurations
{
    public class OfferConditionConfiguration : IEntityTypeConfiguration<OfferCondition>
    {
        public void Configure(EntityTypeBuilder<OfferCondition> builder)
        {
            builder.Property(x => x.Value)
                   .IsRequired()
                   .HasMaxLength(500);

            builder.HasIndex(x => new { x.OfferId, x.Field });
        }
    }
}
