using GradeX.Domain.Entities.Customers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace GradeX.Infrastructure.Data.Configurations.Customers
{


    public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            // 🔑 Primary Key
            builder.HasKey(x => x.Id);

            // 🧾 Properties
            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.CustomerType)
                .IsRequired()
                .HasConversion<int>(); // enum → int

            builder.Property(x => x.NationalId)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(x => x.Email)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(x => x.AreaCode)
                .IsRequired()
                .HasMaxLength(10);

            builder.Property(x => x.PhoneNumber)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(x => x.AdditionalAreaCode)
                .HasMaxLength(10);

            builder.Property(x => x.AdditionalPhoneNumber)
                .HasMaxLength(20);

            builder.Property(x => x.BuldingNo)
                .HasMaxLength(20);

            builder.Property(x => x.StreetNo)
                .HasMaxLength(50);

            builder.Property(x => x.Neighborhood)
                .HasMaxLength(100);

            // 🌍 Relations

            // Region
            builder.HasOne(x => x.Region)
                .WithMany(x=>x.Customers) // لو Region مفيهاش Customers
                .HasForeignKey(x => x.RegionId)
                .OnDelete(DeleteBehavior.Restrict);

            // Country
            builder.HasOne(x => x.lKCountries)
                .WithMany(x => x.Customers) // لو Region مفيهاش Customers
                .HasForeignKey(x => x.LKCountryId)
                .OnDelete(DeleteBehavior.Restrict);
            // Country
            builder.HasOne(x => x.Grade)
                .WithMany(x => x.Customers) // لو Region مفيهاش Customers
                .HasForeignKey(x => x.GradeId)
                .OnDelete(DeleteBehavior.Restrict);            // Country
            builder.HasOne(x => x.Classroom)
                .WithMany(x => x.Customers) // لو Region مفيهاش Customers
                .HasForeignKey(x => x.ClassroomId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Student)
               .WithMany(x => x.Customers) // لو Region مفيهاش Customers
               .HasForeignKey(x => x.StudentId)
               .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.SchoolBranch)
             .WithMany(x => x.Customers) // لو Region مفيهاش Customers
             .HasForeignKey(x => x.SchoolBranchId)
             .OnDelete(DeleteBehavior.Restrict);

            // 🧾 Invoices (One-to-Many)
            builder.HasMany(x => x.Invoices)
                .WithOne(i => i.Customer)
                .HasForeignKey(i => i.CustomerId)
                .OnDelete(DeleteBehavior.NoAction);

            // 🚀 Indexes (اختياري لكن مهم)
            builder.HasIndex(x => x.NationalId).IsUnique();
            builder.HasIndex(x => x.Email);
        }
    }
}
