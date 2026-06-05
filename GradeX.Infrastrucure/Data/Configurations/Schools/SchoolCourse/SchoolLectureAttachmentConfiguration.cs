
using GradeX.Domain.Entities.School.SchoolCourse;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Schools.TrainingCourse
{
    public class SchoolLectureAttachmentConfiguration
        : IEntityTypeConfiguration<SchoolLectureAttachment>
    {
        public void Configure(EntityTypeBuilder<SchoolLectureAttachment> builder)
        {
            builder.ToTable("SchoolLectureAttachments");
            builder.HasKey(la => la.Id);

            builder.Property(x => x.FileName)
                .HasMaxLength(300);

            builder.Property(x => x.FileUrl)
                .IsRequired()
                .HasMaxLength(1000);

            builder.HasOne(x => x.SchoolLecture)
                .WithMany(x => x.Attachments)
                .HasForeignKey(x => x.SchoolLectureId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
