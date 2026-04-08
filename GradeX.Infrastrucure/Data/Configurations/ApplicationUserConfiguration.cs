using GradeX.Domain.Entities.UserManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class ApplicationUserConfiguration
    : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        // PhoneNumber
        builder.Property(u => u.PhoneNumber)
               .HasMaxLength(20);

        // CountryCode
        builder.Property(u => u.CountryCode)
               .HasMaxLength(5)
               .IsRequired();

        // Index (Phone + Country)
        builder.HasIndex(u => new { u.PhoneNumber, u.CountryCode })
               .HasDatabaseName("IX_User_Phone_Country")
               .IsUnique(); // مهم جداً
    }
}
