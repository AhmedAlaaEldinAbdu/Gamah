using GradeX.Domain.Entities.Teachers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Teachers
{
    public class TeacherFavoriteJobAdvertisementConfigration : IEntityTypeConfiguration<TeacherFavoriteJobAdvertisement>
    {
        public void Configure(EntityTypeBuilder<TeacherFavoriteJobAdvertisement> builder)
        {
            builder.HasOne(tm => tm.Teacher)
                .WithMany(t => t.FavoriteJobAdvertisements)
                .HasForeignKey(tm => tm.TeacherId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(tm => tm.JobAdvertisement)
                   .WithMany(t => t.TeacherFavoriteJobAdvertisements)
                   .HasForeignKey(tm => tm.JobAdvertisementId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
