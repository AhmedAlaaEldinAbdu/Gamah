using GradeX.Domain.Entities.Students;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Students
{
    public class StudentApplicationConfiguration : IEntityTypeConfiguration<StudentApplication>
    {
        public void Configure(EntityTypeBuilder<StudentApplication> builder)
        {
            // Table Name
            builder.ToTable("StudentApplications");

            // Primary Key
            builder.HasKey(x => x.Id);

            // Status (Enum)
            builder.Property(x => x.Status)
                   .IsRequired()
                   .HasConversion<int>();

            // Total
            builder.Property(x => x.Total)
                   .HasColumnType("decimal(18,2)");

            // =========================
            // Relationships
            // =========================

            // Student
            builder.HasOne(x => x.Student)
                   .WithMany(x=>x.StudentApplications)
                   .HasForeignKey(x => x.StudentId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Grade
            builder.HasOne(x => x.Grade)
                   .WithMany(x => x.StudentApplications)
                   .HasForeignKey(x => x.GradeId)
                   .OnDelete(DeleteBehavior.Restrict);
            // Grade
            builder.HasOne(x => x.InstallmentPlan)
                   .WithMany(x => x.StudentApplications)
                   .HasForeignKey(x => x.InstallmentPlanId)
                   .OnDelete(DeleteBehavior.Restrict);

            // TuitionFees
            builder.HasOne(x => x.TuitionFees)
                   .WithMany(x => x.StudentApplications)
                   .HasForeignKey(x => x.TuitionFeesId)
                   .OnDelete(DeleteBehavior.Restrict);

            // SchoolBranche
            builder.HasOne(x => x.SchoolBranche)
                   .WithMany(x => x.StudentApplications)
                   .HasForeignKey(x => x.SchoolBrancheId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Payment Method
            builder.HasOne(x => x.lKPaymentMethod)
                   .WithMany(x=>x.StudentApplications)
                   .HasForeignKey(x => x.lKPaymentMethodId)
                   .OnDelete(DeleteBehavior.Restrict);

            // StudentApplicationOffers
            builder.HasMany(x => x.StudentApplicationOffers)
                   .WithOne(x => x.StudentApplication)
                   .HasForeignKey(x => x.StudentApplicationId);

            // StudentApplicationPaidService
            builder.HasMany(x => x.StudentAspplicationPaidService)
                   .WithOne(x => x.StudentApplication)
                   .HasForeignKey(x => x.StudentApplicationId);
        }
    }
}
