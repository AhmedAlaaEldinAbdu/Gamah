using GradeX.Domain.Entities.School.RegistrationAnouncements;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Schools.RegistrationAnouncementConfig
{
    public class RegistrationAnouncementGradeConfigation : IEntityTypeConfiguration<RegistrationAnouncementGrade>
    {
        public void Configure(EntityTypeBuilder<RegistrationAnouncementGrade> builder)
        {
            builder.HasOne(x => x.Grade)
               .WithMany(s => s.RegistrationAnouncementGrade) 
               .HasForeignKey(x => x.GradeId)
               .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.RegistrationAnouncement)
               .WithMany(s => s.RegistrationAnouncementGrade) 
               .HasForeignKey(x => x.RegistrationAnouncementId)
               .OnDelete(DeleteBehavior.Restrict);


        }
    }
}
