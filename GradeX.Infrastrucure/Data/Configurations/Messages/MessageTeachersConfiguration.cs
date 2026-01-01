using GradeX.Domain.Entities.Messages;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Persistence.Configurations.Messages
{
    public class MessageTeachersConfiguration : IEntityTypeConfiguration<MessageTeachers>
    {
        public void Configure(EntityTypeBuilder<MessageTeachers> builder)
        {
            // Table Name
            builder.ToTable("MessageTeachers");

            // Primary Key
            builder.HasKey(x => x.Id);

            // Teacher Relation (Required)
            builder.HasOne(x => x.Teacher)
                   .WithMany(t => t.MessageTeachers)
                   .HasForeignKey(x => x.TeacherId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Message Relation (Required)
            builder.HasOne(x => x.Message)
                   .WithMany(m => m.MessageTeachers)
                   .HasForeignKey(x => x.MessageId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Indexes (Performance)
            builder.HasIndex(x => x.TeacherId);
            builder.HasIndex(x => x.MessageId);

      
        }
    }
}
