
using GradeX.Domain.Entities.School;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Schools
{
    public class TuitionFeesConfiguration : IEntityTypeConfiguration<Domain.Entities.School.TuitionFees>
    {
        public void Configure(EntityTypeBuilder<Domain.Entities.School.TuitionFees> builder)
        {
            builder.ToTable("TuitionFees");

            // Primary Key
            builder.HasKey(la => la.Id);

            // Relationships
            builder.HasOne(la => la.SchoolBranches)
                .WithMany(f => f.TuitionFees)
                .HasForeignKey(la => la.SchoolBrancheId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(la => la.LKSchoolStage)
               .WithMany(f => f.TuitionFees)
               .HasForeignKey(la => la.LKSchoolStageId)
               .OnDelete(DeleteBehavior.SetNull);
        }


    }
}
