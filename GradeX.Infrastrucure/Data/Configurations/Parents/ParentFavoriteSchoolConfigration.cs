using GradeX.Domain.Entities.Parents;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Parents
{
    public class ParentFavoriteSchoolConfigration : IEntityTypeConfiguration<ParentFavoriteSchool>
    {
        public void Configure(EntityTypeBuilder<ParentFavoriteSchool> builder)
        {
            builder.HasOne(tm => tm.Parent)
               .WithMany(t => t.ParentFavoriteSchools)
               .HasForeignKey(tm => tm.ParentId)
               .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(tm => tm.SchoolBranche)
                   .WithMany(t => t.ParentFavoriteSchools)
                   .HasForeignKey(tm => tm.SchoolBranchId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
