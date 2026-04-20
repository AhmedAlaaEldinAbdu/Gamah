using GradeX.Domain.Entities.RegistrationAdvertisements;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.RegistrationAdvertisements
{
    public class RegistrationAdvertisementConfigruation
        : IEntityTypeConfiguration<RegistrationAdvertisement>
    {
        public void Configure(EntityTypeBuilder<RegistrationAdvertisement> builder)
        {
            builder.ToTable("RegistrationAdvertisements");

            builder.HasKey(x => x.Id);

            // العلاقة مع LKSchoolStage
            builder.HasMany(x => x.RegistrationAdvertisementSchoolStages)
                   .WithOne(x => x.RegistrationAdvertisement)
                   .HasForeignKey(x => x.RegistrationAdvertisementId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.StartDate)
                   .IsRequired();

            builder.Property(x => x.EndDate)
                   .IsRequired();

            builder.Property(x => x.Status)
                   .IsRequired();

            // Index مهم للبحث
            builder.HasIndex(x => x.Status);
        }
    }
}
