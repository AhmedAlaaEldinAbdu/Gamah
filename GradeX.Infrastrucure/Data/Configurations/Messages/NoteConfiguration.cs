using GradeX.Domain.Entities.Notes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Persistence.Configurations.Notes
{
    public class NoteConfiguration : IEntityTypeConfiguration<Note>
    {
        public void Configure(EntityTypeBuilder<Note> builder)
        {
            // Table
            builder.ToTable("Notes");

            // Primary Key
            builder.HasKey(x => x.Id);

            // Note Content
            builder.Property(x => x.note)
                   .IsRequired()
                   .HasMaxLength(2000);

            // NoteType (Enum)
            builder.Property(x => x.NoteType)
                   .HasConversion<int>()
                   .IsRequired();

            // School Branch (Optional)
            builder.HasOne(x => x.SchoolBranches)
                   .WithMany()
                   .HasForeignKey(x => x.SchoolBranchesId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Student (Required)
            builder.HasOne(x => x.Student)
                   .WithMany(s => s.Notes)
                   .HasForeignKey(x => x.StudentId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Attachments
            builder.HasMany(x => x.NoteAttachments)
                   .WithOne(a => a.Note)
                   .HasForeignKey(a => a.NoteId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            builder.HasIndex(x => x.StudentId);
            builder.HasIndex(x => x.NoteType);
            builder.HasIndex(x => x.SchoolBranchesId);


        }
    }
}
