using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using GradeX.Domain.Entities.SchoolOwners;

namespace GradeX.Infrastructure.Data.Configurations.SchoolOwners
{
    public class SchoolOwnerConfiguration
        : IEntityTypeConfiguration<SchoolOwner>
    {
        public void Configure(EntityTypeBuilder<SchoolOwner> builder)
        {
            builder.ToTable("SchoolOwners");

            builder.HasKey(x => x.Id);

            // UserId required
            builder.Property(x => x.UserId)
                   .IsRequired();

            // Relationship (One-to-One)
            builder.HasOne(x => x.User)
                   .WithOne() // أو .WithOne(u => u.SchoolOwner) لو عندك navigation في ApplicationUser
                   .HasForeignKey<SchoolOwner>(x => x.UserId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}