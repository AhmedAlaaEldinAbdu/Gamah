using GradeX.Domain.Entities.Notifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Infrastructure.Data.Configurations.Notifications
{
    public class DeviceTokenConfiguration : IEntityTypeConfiguration<DeviceToken>
    {
        public void Configure(EntityTypeBuilder<DeviceToken> builder)
        {
            builder.Property(dt => dt.UserId)
                .IsRequired();
            builder.Property(dt => dt.Token)
                .IsRequired()
                .HasMaxLength(512);
            builder.Property(dt => dt.Platform)
                .IsRequired();


            builder.HasOne(dt => dt.User)
                .WithMany(u => u.DeviceTokens)
                .HasForeignKey(dt => dt.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => new { x.UserId, x.Token, x.Platform })
                .IsUnique();

        }
    }
}
