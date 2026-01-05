

using GradeX.Domain.Entities.School;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Schools
{
    public class OfferConfiguration : IEntityTypeConfiguration<Offer>
    {
        public void Configure(EntityTypeBuilder<Offer> builder)
        {
            builder.ToTable("Offers", t =>
            {
                // Date range
                t.HasCheckConstraint(
                    "CK_Offer_DateRange",
                    "[StartDate] < [EndDate]"
                );

                // Amount vs Percentage
                t.HasCheckConstraint(
                    "CK_Offer_AmountOrPercentage",
                    "([OfferType] = 1 AND [Amount] IS NOT NULL AND [Amount] > 0 AND [Percentage] IS NULL) " +
                    "OR ([OfferType] = 2 AND [Percentage] IS NOT NULL AND [Percentage] > 0 AND [Percentage] <= 100 AND [Amount] IS NULL)"
                );
            });
            // Primary Key
            builder.HasKey(la => la.Id);

            // Relationships
            builder.HasOne(la => la.SchoolBranches)
                .WithMany(f => f.Offers)
                .HasForeignKey(la => la.SchoolBrancheId)
                .OnDelete(DeleteBehavior.Cascade);


            builder.HasIndex(x => new { x.SchoolBrancheId, x.IsActive, x.StartDate, x.EndDate });

            builder.HasMany(x => x.Conditions)
                   .WithOne(x => x.Offer)
                   .HasForeignKey(x => x.OfferId)
                   .OnDelete(DeleteBehavior.Cascade);

         
       
        }
    }
}
