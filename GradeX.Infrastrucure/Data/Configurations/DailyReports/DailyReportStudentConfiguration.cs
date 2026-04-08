using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Infrastructure.Data.Configurations.DailyReports
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using GradeX.Domain.Entities.DailyReports;

    public class DailyReportStudentConfiguration : IEntityTypeConfiguration<DailyReportStudent>
    {
        public void Configure(EntityTypeBuilder<DailyReportStudent> builder)
        {
            builder.ToTable("DailyReportStudents");

            builder.HasKey(x => x.Id);

            // Relation with DailyReport
            builder.HasOne(x => x.DailyReport)
                   .WithMany(x => x.DailyReportStudents)
                   .HasForeignKey(x => x.DailyReportId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Relation with Student
            builder.HasOne(x => x.Student)
                   .WithMany(x => x.DailyReportStudents)
                   .HasForeignKey(x => x.StudentId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Prevent duplicate student in same report
            builder.HasIndex(x => new { x.DailyReportId, x.StudentId })
                   .IsUnique();
        }
    }

}
