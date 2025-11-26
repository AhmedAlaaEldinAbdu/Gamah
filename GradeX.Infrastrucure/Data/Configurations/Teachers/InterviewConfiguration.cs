using GradeX.Domain.Entities.Teachers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class InterviewConfiguration : IEntityTypeConfiguration<Interview>
{
    public void Configure(EntityTypeBuilder<Interview> builder)
    {
        builder.ToTable("Interviews");

        builder.HasKey(x => x.Id);

        builder.HasOne(i => i.SchoolBranches)
       .WithMany(j => j.Interviews)
       .HasForeignKey(i => i.SchoolBranchesId)
       .OnDelete(DeleteBehavior.Cascade);
        //-----------------------
        // Job Advertisement
        //-----------------------
        builder.HasOne(i => i.JobAdvertisement)
               .WithMany(j => j.Interviews)
               .HasForeignKey(i => i.JobAdvertisementId)
               .OnDelete(DeleteBehavior.Cascade);

        //-----------------------
        // Teacher → Interviews (معلم)
        //-----------------------
        builder.HasOne(i => i.Teacher)
               .WithMany(t => t.Interviews)
               .HasForeignKey(i => i.TeacherId)
               .OnDelete(DeleteBehavior.Restrict);

        //-----------------------
        // Teacher → SupervisedInterviews (مشرف)
        //-----------------------
        builder.HasOne(i => i.Supervisor)
               .WithMany(t => t.SupervisedInterviews)
               .HasForeignKey(i => i.SupervisorId)
               .OnDelete(DeleteBehavior.Restrict);

        //-----------------------
        // Dates & Times
        //-----------------------
        builder.Property(i => i.InterviewDate).IsRequired();

        builder.Property(i => i.StartTime).IsRequired();

        builder.Property(i => i.EndTime).IsRequired(false);

        //-----------------------
        // Enum
        //-----------------------
        builder.Property(i => i.InterViewType)
               .HasConversion<int>()
               .IsRequired(false);
    }
}
