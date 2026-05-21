using GradeX.Domain.Entities.UserManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Infrastructure.Data.Configurations
{


    public class ApplicationRoleConfiguration : IEntityTypeConfiguration<ApplicationRole>
    {
        public void Configure(EntityTypeBuilder<ApplicationRole> builder)
        {

            // IdentityDbContext افتراضياً بيسميها AspNetRoles، سيبها زي ما هي
            builder.ToTable("AspNetRoles");

            builder.Property(r => r.Description)
                .HasMaxLength(500);

            builder.Property(r => r.Scope)
                .IsRequired()
                .HasConversion<int>();

            builder.Property(r => r.IsSystemDefined)
                .HasDefaultValue(false);

            // ===== أهم نقطة في الـ file ده =====
            // ASP.NET Identity افتراضياً بيعمل unique index اسمه "RoleNameIndex" على NormalizedName.
            // ده هيمنع مدرستين من إنهم يعملوا role بنفس الاسم. لازم نلغيه ونعمل composite.

            // امسح الـ index الافتراضي بإنك تعمله non-unique بنفس الاسم
            builder.HasIndex(r => r.NormalizedName)
                .HasDatabaseName("RoleNameIndex")
                .IsUnique(false);

            // composite unique: نفس اسم الـ role مسموح بين المدارس المختلفة
            // (مدرسة A فيها "معلم" ومدرسة B فيها "معلم" = OK)
            builder.HasIndex(r => new { r.NormalizedName, r.SchoolBranchId })
                .IsUnique()
                .HasDatabaseName("IX_AspNetRoles_NormalizedName_SchoolBranchId");

            // Tenant FK
            builder.HasOne(r => r.SchoolBranch)
                .WithMany()
                .HasForeignKey(r => r.SchoolBranchId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired(false);

            builder.HasIndex(r => r.SchoolBranchId)
                .HasDatabaseName("IX_AspNetRoles_SchoolBranchId");

        }
    }

}

