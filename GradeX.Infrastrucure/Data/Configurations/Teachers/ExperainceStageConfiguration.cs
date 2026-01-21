using GradeX.Domain.Entities.Teachers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Persistence.Configurations.Teachers
{
    public class ExperainceStageConfiguration : IEntityTypeConfiguration<ExperainceStage>
    {
        public void Configure(EntityTypeBuilder<ExperainceStage> builder)
        {
            // Table Name
            builder.ToTable("ExperainceStages");

            // Primary Key
            builder.HasKey(es => es.Id);

            // Relationship with Experaince
            builder.HasOne(es => es.Experaince)
                   .WithMany(e => e.ExperainceStages) 
                   .HasForeignKey(es => es.ExperainceId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Relationship with LKSchoolStage
            builder.HasOne(es => es.LKSchoolStage)
                   .WithMany(e => e.ExperainceStages) 
                   .HasForeignKey(es => es.LKSchoolStageId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
