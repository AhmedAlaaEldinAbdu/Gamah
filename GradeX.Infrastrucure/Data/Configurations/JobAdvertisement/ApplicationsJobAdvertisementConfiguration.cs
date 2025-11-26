using GradeX.Domain.Entities.School;
using GradeX.Domain.Entities.Teachers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class ApplicationsJobAdvertisementConfiguration : IEntityTypeConfiguration<ApplicationsJobAdvertisement>
{
    public void Configure(EntityTypeBuilder<ApplicationsJobAdvertisement> builder)
    {
        builder.ToTable("ApplicationsJobAdvertisements");

        // Primary Key
        builder.HasKey(x => x.Id);

        // Relation: Applications (many) → JobAdvertisement (one)
        builder.HasOne(x => x.JobAdvertisement)
               .WithMany(j => j.ApplicationsJobAdvertisements)
               .HasForeignKey(x => x.JobAdvertisementId)
               .OnDelete(DeleteBehavior.Cascade);

        // Relation: Applications (many) → Teacher (one)  
        builder.HasOne(x => x.Teacher)
               .WithMany(j => j.ApplicationsJobAdvertisements)
               .HasForeignKey(x => x.TeacherId)
               .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(x => x.LKSchoolStage)
              .WithMany(j => j.ApplicationsJobAdvertisements)
              .HasForeignKey(x => x.LKSchoolStageId)
              .OnDelete(DeleteBehavior.SetNull);
        // لأن TeacherId nullable

        // Optional Guid
        builder.Property(x => x.TeacherId)
               .IsRequired(false);
    }
}
