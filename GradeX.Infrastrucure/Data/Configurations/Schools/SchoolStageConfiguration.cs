using GradeX.Domain.Entities.School;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Persistence.Configurations.Schools
{
    public class SchoolStageConfiguration : IEntityTypeConfiguration<SchoolStage>
    {
        public void Configure(EntityTypeBuilder<SchoolStage> builder)
        {
            builder.ToTable("SchoolStages");

            builder.HasKey(ss => ss.Id);

            builder.HasOne(ss => ss.School)
                .WithMany(s => s.SchoolStages)
                .HasForeignKey(ss => ss.SchoolId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(ss => ss.LKSchoolStage)
                .WithMany(ls => ls.SchoolStages)
                .HasForeignKey(ss => ss.LKSchoolStageId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(ss => new { ss.SchoolId, ss.LKSchoolStageId })
                .IsUnique(); // عشان متتكررش نفس المرحلة لنفس المدرسة
        }
    }
}
