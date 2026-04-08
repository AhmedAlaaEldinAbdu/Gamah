using GradeX.Domain.Entities.Students;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Students
{
    public class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.ToTable("Students");

            builder.HasKey(s => s.Id);

            // Properties
            builder.Property(s => s.FirstName)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(s => s.SecondName)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(s => s.ThirdName)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(s => s.FourthName)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(s => s.DateOfBirth)
                   .IsRequired();

            builder.Property(s => s.HasDisability)
                   .IsRequired();

            builder.Property(s => s.DisabilityType)
                   .HasMaxLength(100);

            builder.Property(s => s.MotherNumber)
                   .HasMaxLength(20);

            builder.Property(s => s.MotherCountryCode)
                   .HasMaxLength(5);

            builder.Property(s => s.EmergencyNumber)
                   .HasMaxLength(20);

            builder.Property(s => s.EmergencyCountryCode)
                   .HasMaxLength(5);

            builder.Property(s => s.ProfilePicture)
                   .HasMaxLength(255);

            builder.HasOne(s => s.Classroom)
                      .WithMany(s => s.Students)
                      .HasForeignKey(s => s.ClassroomId)
                      .OnDelete(DeleteBehavior.SetNull);

            // Relationships
            builder.HasOne(s => s.lKCountries)
                   .WithMany(s => s.Students)
                   .HasForeignKey(s => s.LKCountryId)
                   .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(s => s.Nationality)
                     .WithMany(s => s.StudentsByNationality)
                     .HasForeignKey(s => s.NationalityId)
                     .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(s => s.SchoolBranches)
                   .WithMany(s => s.Students)
                   .HasForeignKey(s => s.SchoolBrancheId)
                   .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(s => s.Grade)
                   .WithMany(s => s.Students)
                   .HasForeignKey(s => s.GradeId)
                   .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(s => s.Parent)
                   .WithMany(s => s.Students)
                   .HasForeignKey(s => s.ParentId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(w => w.LessonsStudent)
                .WithOne(s => s.Student)
                .HasForeignKey(s => s.StudentId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
