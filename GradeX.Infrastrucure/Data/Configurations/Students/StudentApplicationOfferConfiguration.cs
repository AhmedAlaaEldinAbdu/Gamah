using GradeX.Domain.Entities.Students;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Infrastructure.Data.Configurations.Students
{
    public class StudentApplicationOfferConfiguration
           : IEntityTypeConfiguration<StudentApplicationOffer>
    {
        public void Configure(EntityTypeBuilder<StudentApplicationOffer> builder)
        {
            // Table
            builder.ToTable("StudentApplicationOffers");

            // Primary Key
            builder.HasKey(x => x.Id);

            // =========================
            // Relationships
            // =========================

            // StudentApplication (Many Offers -> One Application)
            builder.HasOne(x => x.StudentApplication)
                   .WithMany(x => x.StudentApplicationOffers)
                   .HasForeignKey(x => x.StudentApplicationId)
                   .OnDelete(DeleteBehavior.Cascade);

            // TuitionFeesPaidService
            builder.HasOne(x => x.TuitionFeesPaidService)
                   .WithMany()
                   .HasForeignKey(x => x.TuitionFeesPaidServiceId)
                   .OnDelete(DeleteBehavior.Restrict);

            // =========================
            // Indexes (Optional but Recommended)
            // =========================
            builder.HasIndex(x => new
            {
                x.StudentApplicationId,
                x.TuitionFeesPaidServiceId
            }).IsUnique();
        }
    }
}
