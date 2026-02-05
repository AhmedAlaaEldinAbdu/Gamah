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
            builder.HasOne(x => x.LKSchoolStage)
                   .WithMany(x=>x.RegistrationAdvertisements) 
                   .HasForeignKey(x => x.LKSchoolStageId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.StartDate)
                   .IsRequired();

            builder.Property(x => x.EndDate)
                   .IsRequired();

            builder.Property(x => x.Status)
                   .IsRequired();

            // Index مهم للبحث
            builder.HasIndex(x => x.LKSchoolStageId);
            builder.HasIndex(x => x.Status);
        }
    }
}
