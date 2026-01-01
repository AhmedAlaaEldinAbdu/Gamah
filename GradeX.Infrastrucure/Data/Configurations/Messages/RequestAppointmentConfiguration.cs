using GradeX.Domain.Entities.Messages;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Persistence.Configurations.Messages
{
    public class RequestAppointmentConfiguration
        : IEntityTypeConfiguration<RequestAppointment>
    {
        public void Configure(EntityTypeBuilder<RequestAppointment> builder)
        {
            // Table
            builder.ToTable("RequestAppointments");

            // PK
            builder.HasKey(x => x.Id);

            // Reason
            builder.Property(x => x.Reason)
                   .IsRequired()
                   .HasMaxLength(1000);

            // Date
            builder.Property(x => x.Date)
                   .IsRequired();

            // School Branch (Optional)
            builder.HasOne(x => x.SchoolBranches)
                   .WithMany(s => s.RequestAppointments)
                   .HasForeignKey(x => x.SchoolBranchesId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Student (Required)
            builder.HasOne(x => x.Student)
                   .WithMany(s => s.RequestAppointments)
                   .HasForeignKey(x => x.StudentId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Parent (Optional)
            builder.HasOne(x => x.Parent)
                   .WithMany(p => p.RequestAppointments)
                   .HasForeignKey(x => x.ParentId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Enums
            builder.Property(x => x.AppointmentReciver)
                   .HasConversion<int>()
                   .IsRequired();

            builder.Property(x => x.AppointmentSender)
                   .HasConversion<int>()
                   .IsRequired();

            // Indexes
            builder.HasIndex(x => x.StudentId);
            builder.HasIndex(x => x.ParentId);
            builder.HasIndex(x => x.Date);

      
        }
    }
}
