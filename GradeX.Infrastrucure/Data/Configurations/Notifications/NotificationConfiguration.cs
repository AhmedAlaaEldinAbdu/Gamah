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
    public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
    {
        public void Configure(EntityTypeBuilder<Notification> builder)
        {
            builder.Property(n => n.Title).IsRequired().HasMaxLength(256);
            builder.Property(n => n.Body).IsRequired().HasMaxLength(1024);
            builder.Property(n => n.Target1).HasMaxLength(200);
            builder.Property(n => n.Target2).HasMaxLength(200);
            builder.Property(n => n.IsRead).IsRequired();
            builder.Property(n => n.Source).IsRequired().HasMaxLength(30);

            builder.HasOne(n => n.User)
                .WithMany(u => u.Notifications)
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(n => new { n.CorrelationId, n.UserId }).IsUnique();

        }
    }
}
