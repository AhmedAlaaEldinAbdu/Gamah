using GradeX.Domain.Entities.LookUps;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.LookUps
{
    public class LKSchoolStageConfigration : IEntityTypeConfiguration<LKSchoolStage>
    {
        public void Configure(EntityTypeBuilder<LKSchoolStage> builder)
        {
            // Table Name
            builder.ToTable("LKSchoolStages");

            // Primary Key
            builder.HasKey(f => f.Id);

            builder.Property(e => e.ArabicName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(e => e.EnglishName)
                .IsRequired()
                .HasMaxLength(100);

            builder.HasMany(s => s.SchoolStages)
                   .WithOne(ss => ss.LKSchoolStage)
                   .HasForeignKey(ss => ss.LKSchoolStageId)
                   .OnDelete(DeleteBehavior.Restrict);
            builder.HasMany(x => x.RegistrationAdvertisementSchoolStages)
               .WithOne(x => x.LKSchoolStage)
               .HasForeignKey(x => x.LKSchoolStageId)
               .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(a => a.Grades)
            .WithOne(g => g.LKSchoolStage)
            .HasForeignKey(g => g.LKSchoolStageId)
            .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
