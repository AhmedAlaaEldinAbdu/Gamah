using GradeX.Domain.Entities.Messages;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Persistence.Configurations.Messages
{
    public class MessageConfiguration : IEntityTypeConfiguration<Message>
    {
        public void Configure(EntityTypeBuilder<Message> builder)
        {
            // Table Name
            builder.ToTable("Messages");

            // Primary Key
            builder.HasKey(x => x.Id);

            // Properties
            builder.Property(x => x.message)
                   .IsRequired()
                   .HasMaxLength(2000);

            // SchoolBranches Relation (Optional)
            builder.HasOne(x => x.SchoolBranches)
                   .WithMany(s => s.Messages)
                   .HasForeignKey(x => x.SchoolBranchesId)
           .OnDelete(DeleteBehavior.NoAction);

            // Student Relation (Required)
            builder.HasOne(x => x.Student)
                   .WithMany(s => s.Messages)
                   .HasForeignKey(x => x.StudentId)
           .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.Teacher)
                  .WithMany(s => s.Messages)
                  .HasForeignKey(x => x.TeacherId)
           .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.Grade)
            .WithMany(s => s.Messages)
            .HasForeignKey(x => x.GradeId)
           .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.Classroom)
                  .WithMany(s => s.Messages)
                  .HasForeignKey(x => x.ClassroomId)
           .OnDelete(DeleteBehavior.NoAction);

            // MessageTeachers Relation
            builder.HasMany(x => x.MessageTeachers)
                   .WithOne(mt => mt.Message)
                   .HasForeignKey(mt => mt.MessageId)
           .OnDelete(DeleteBehavior.NoAction);

            // MessageAttachments Relation
            builder.HasMany(x => x.MessageAtachments)
                   .WithOne(ma => ma.Message)
                   .HasForeignKey(ma => ma.MessageId)
                     .OnDelete(DeleteBehavior.NoAction);


        }
    }
}
