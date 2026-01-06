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
                   .WithMany(t => t.TeacherLanguages) 
                   .HasForeignKey(tl => tl.LKLanguageId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Relationship with LKLevel (Language Level)
            builder.HasOne(tl => tl.LKLanguageLevel)
                   .WithMany(t => t.TeacherLanguages) 
                   .HasForeignKey(tl => tl.LKLanguageLevelId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
