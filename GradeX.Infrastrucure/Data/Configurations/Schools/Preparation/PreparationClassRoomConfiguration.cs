
using GradeX.Domain.Entities.School;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Data.Configurations.Schools.Preparation
{
    public class PreparationClassRoomConfiguration : IEntityTypeConfiguration<Domain.Entities.School.PreparationClassRoom>
    {
        public void Configure(EntityTypeBuilder<PreparationClassRoom> builder)
        {
            builder.ToTable("PreparationClassRooms");

            // Primary Key
            builder.HasKey(la => la.Id);

            // Relationships
            builder.HasOne(la => la.Preparation)
                .WithMany(f => f.PreparationClassRooms)
                .HasForeignKey(la => la.PreparationId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(la => la.ClassRoom)
                .WithMany(f => f.PreparationClassRooms)
                .HasForeignKey(la => la.ClassRoomId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
