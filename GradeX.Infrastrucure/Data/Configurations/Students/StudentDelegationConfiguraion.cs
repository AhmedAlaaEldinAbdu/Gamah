

using GradeX.Domain.Entities.Students;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Students
{
    public class StudentDelegationConfiguraion : IEntityTypeConfiguration<Domain.Entities.Students.StudentDelegation>
    {
        public void Configure(EntityTypeBuilder<StudentDelegation> builder)
        {
            builder.ToTable("StudentDelegations");

            // Primary Key
            builder.HasKey(x => x.Id);

            builder.Property(x => x.MobileNumber)
               .IsRequired(false);
            // =========================
            // Relationships
            // =========================

            // StudentApplication (One Application -> Many Paid Services)
            builder.HasOne(x => x.Student)
                   .WithMany(x => x.StudentDelegations)
                   .HasForeignKey(x => x.StudentId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
