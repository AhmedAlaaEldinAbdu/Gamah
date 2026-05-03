using GradeX.Domain.Entities.Parents;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Parents
{
    public class ParentConfigration : IEntityTypeConfiguration<Parent>
    {
        public void Configure(EntityTypeBuilder<Parent> builder)
        {
            builder.ToTable("Parents");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.UserId)
                .IsRequired();

            builder.Property(t => t.IdentityType)
                .HasConversion<int>();

            builder.HasOne(p => p.User)
                .WithOne()
                .HasForeignKey<Parent>(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(t => t.Nationality)
                .WithMany(t => t.Parents)
                .HasForeignKey(t => t.NationalityId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}