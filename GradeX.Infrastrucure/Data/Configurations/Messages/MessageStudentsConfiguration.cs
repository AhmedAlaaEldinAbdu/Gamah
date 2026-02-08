using GradeX.Domain.Entities.Messages;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Persistence.Configurations.Messages
{
    public class MessageStudentsConfiguration : IEntityTypeConfiguration<MessageStudents>
    {
        public void Configure(EntityTypeBuilder<MessageStudents> builder)
        {
            builder.ToTable("MessageStudents");

            builder.HasKey(x => x.Id);

            builder.HasOne(ms => ms.Message)
                   .WithMany(m => m.MessageStudents)
                   .HasForeignKey(ms => ms.MessageId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(ms => ms.Student)
                   .WithMany(s => s.MessageStudents)
                   .HasForeignKey(ms => ms.StudentId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
