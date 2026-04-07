using GradeX.Domain.Entities.School.RegistrationAnouncements;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Schools.RegistrationAnouncementConfig
{
    public class RegistrationAnouncementConfiguration : IEntityTypeConfiguration<RegistrationAnouncement>
    {
        public void Configure(EntityTypeBuilder<RegistrationAnouncement> builder)
        {
            builder.ToTable("RegistrationAnouncements");

            // Key
            builder.HasKey(x => x.Id);

            // Properties
            builder.Property(x => x.StartDate)
                   .IsRequired();

            builder.Property(x => x.EndDate)
                   .IsRequired();

            builder.Property(x => x.RegistrationAnouncementStatus)
                   .IsRequired()
                   .HasConversion<int>();
        }
    }
}