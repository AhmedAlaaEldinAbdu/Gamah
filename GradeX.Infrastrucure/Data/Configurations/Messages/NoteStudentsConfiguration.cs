using GradeX.Domain.Entities.Notes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Infrastructure.Data.Configurations.Messages
{
    public class NoteStudentsConfiguration : IEntityTypeConfiguration<NoteStudents>
    {
        public void Configure(EntityTypeBuilder<NoteStudents> builder)
        {
            // Primary Key
            builder.HasKey(x => x.Id); // لو BaseAuditableEntity فيها Id

            // Relationships

            builder.HasOne(x => x.Student)
                   .WithMany(s => s.NoteStudents)
                   .HasForeignKey(x => x.StudentId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Note)
                   .WithMany(n => n.NoteStudents)
                   .HasForeignKey(x => x.NoteId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Optional: Table name
            builder.ToTable("NoteStudents");
        }
    }
}
