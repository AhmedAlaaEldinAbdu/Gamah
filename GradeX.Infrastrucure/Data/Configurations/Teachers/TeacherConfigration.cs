using GradeX.Domain.Entities.Parents;
using GradeX.Domain.Entities.Teachers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Infrastructure.Data.Configurations.Teachers
{
    public class TeacherConfigration : IEntityTypeConfiguration<Teacher>
    {
        public void Configure(EntityTypeBuilder<Teacher> builder)
        {
            builder.ToTable("Teachers");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.UserId)
                .IsRequired();

            builder.HasOne(p => p.User)
                .WithOne()
                .HasForeignKey<Teacher>(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(p => p.SchoolBranches)
               .WithMany(x=>x.Teachers)
               .HasForeignKey(p => p.SchoolBrancheId)
               .OnDelete(DeleteBehavior.Cascade);




        }
    }
}