using GradeX.Domain.Entities.Students;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Students
{
    public class StudentApplicationPaidServiceConfiguration
        : IEntityTypeConfiguration<StudentApplicationPaidService>
    {
        public void Configure(EntityTypeBuilder<StudentApplicationPaidService> builder)
        {
            // Table
            builder.ToTable("StudentApplicationPaidServices");

            // Primary Key
            builder.HasKey(x => x.Id);

            // =========================
            // Relationships
            // =========================

            // StudentApplication (One Application -> Many Paid Services)
            builder.HasOne(x => x.StudentApplication)
                   .WithMany(x => x.StudentAspplicationPaidService)
                   .HasForeignKey(x => x.StudentApplicationId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Offer
            builder.HasOne(x => x.TuitionFeesPaidService)
                   .WithMany(x=>x.StudentAspplicationPaidService)
                   .HasForeignKey(x => x.TuitionFeesPaidServiceId)
                   .OnDelete(DeleteBehavior.Restrict);

            // =========================
            // Indexes (Recommended)
            // =========================

            builder.HasIndex(x => new
            {
                x.StudentApplicationId,
                x.TuitionFeesPaidServiceId
            }).IsUnique();
        }
    }

}
