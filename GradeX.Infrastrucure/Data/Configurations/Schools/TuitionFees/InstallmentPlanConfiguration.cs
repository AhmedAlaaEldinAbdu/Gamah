
using GradeX.Domain.Entities.School;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Schools.TuitionFees
{
    public class InstallmentPlanConfiguration : IEntityTypeConfiguration<InstallmentPlan>
    {
        public void Configure(EntityTypeBuilder<InstallmentPlan> builder)
        {
            builder.ToTable("InstallmentPlans");

            // Primary Key
            builder.HasKey(f => f.Id);

            builder.HasOne(la => la.TuitionFees)
               .WithMany(f => f.InstallmentPlans)
               .HasForeignKey(la => la.TuitionFeesId)
               .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
