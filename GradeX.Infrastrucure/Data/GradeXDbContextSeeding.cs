using GradeX.Domain.Entities.UserManagement;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;


namespace GradeX.Infrastructure.Data;

public class GradeXDbContextSeeding
{

    public static async Task SeedData(GradeXDbContext GradeXDbContext, string contentRootPath, IConfiguration configuration,
                                        ILogger<GradeXDbContextSeeding> logger, int? retry = 0)
    {
        int retryForAvaiability = retry.Value;
        try
        {


        }
        catch (Exception ex)
        {
            if (retryForAvaiability < 10)
            {
                retryForAvaiability++;

                logger.LogError(ex, "EXCEPTION ERROR while migrating {DbContextName}", nameof(GradeXDbContext));

                await SeedData(GradeXDbContext, contentRootPath, configuration, logger, retryForAvaiability);
            }
        }
    }

    public static async Task SeedSuperAdminAsync(GradeXDbContext context)
    {
        try { 
             
        // التأكد من إنشاء قاعدة البيانات
        await context.Database.EnsureCreatedAsync();

        // التحقق من وجود الدور SuperAdmin
        var superAdminRole = await context.Roles.FirstOrDefaultAsync(r => r.Name == "SuperAdmin");
        if (superAdminRole == null)
        {
            superAdminRole = new ApplicationRole
            {
                Id = Guid.NewGuid().ToString(),
                Name = "SuperAdmin",
                NormalizedName = "SUPERADMIN"
            };
            context.Roles.Add(superAdminRole);
            await context.SaveChangesAsync();
        }

        // التحقق من وجود المستخدم SuperAdmin
        var superAdminUser = await context.Users.FirstOrDefaultAsync(u => u.UserName == "superadmin");
        if (superAdminUser == null)
        {
            var hasher = new PasswordHasher<ApplicationUser>();
            superAdminUser = new ApplicationUser
            {
                Id = Guid.NewGuid().ToString(),
                UserName = "superadmin",
                NormalizedUserName = "SUPERADMIN",
                FullName = "System Super Admin",
                Email = "superadmin@gradex.com",
                NormalizedEmail = "SUPERADMIN@GRADEX.COM",
                PhoneNumber = "+201000000000",
                Auth0Id = string.Empty,
                EmailConfirmed = true,
                PhoneNumberConfirmed = true,
                PasswordHash = hasher.HashPassword(null, "Admin@123") // 🔒 باسورد مشفر
            };

            context.Users.Add(superAdminUser);
            await context.SaveChangesAsync();

            // ربط المستخدم بالدور
            context.UserRoles.Add(new ApplicationUserRole
            {
                UserId = superAdminUser.Id,
                RoleId = superAdminRole.Id
            });

            await context.SaveChangesAsync();
        }
    } catch (Exception ex) {
            throw ex;
    
        }
    }
}
