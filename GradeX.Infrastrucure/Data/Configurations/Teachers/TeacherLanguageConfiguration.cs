using GradeX.Domain.Entities.Teachers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Persistence.Configurations.Teachers
{
    public class TeacherLanguageConfiguration : IEntityTypeConfiguration<TeacherLanguage>
    {
        public void Configure(EntityTypeBuilder<TeacherLanguage> builder)
        {
            // Table Name
            builder.ToTable("TeacherLanguages");

            // Primary Key
            builder.HasKey(tl => tl.Id);

            // Relationship with Teacher
            builder.HasOne(tl => tl.Teacher)
                   .WithMany(t => t.TeacherLanguages)
                   .HasForeignKey(tl => tl.TeacherId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Relationship with LKLanguage
            builder.HasOne(tl => tl.LKLanguage)
                   .WithMany() // نفترض أن LKLanguage ليس له ICollection<TeacherLanguage>
                   .HasForeignKey(tl => tl.LKLanguageId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Relationship with LKLevel (Language Level)
            builder.HasOne(tl => tl.LKLanguageLevel)
                   .WithMany() // نفترض أن LKLevel ليس له ICollection<TeacherLanguage>
                   .HasForeignKey(tl => tl.LKLanguageLevelId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Optional: Configure auditable fields if needed
        }
    }
}
