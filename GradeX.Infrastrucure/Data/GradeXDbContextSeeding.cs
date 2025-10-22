using GradeX.Domain.Entities.UserManagement;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;
using System.Threading.Tasks;

using Newtonsoft.Json;

namespace GradeX.Infrastructure.Data;

public class GradeXDbContextSeeding
{

    public static async Task SeedData(GradeXDbContext _GradeXDbContext, string contentRootPath, IConfiguration configuration,
                                        ILogger<GradeXDbContextSeeding> logger, int? retry = 0)
    {
        int retryForAvaiability = retry.Value;
        try
        {
            await SeedCountriesAsync(_GradeXDbContext);
            await SeedSuperAdminAsync(_GradeXDbContext);
            await SeedAcademicSystemsAsync(_GradeXDbContext);
            await SeedApplicationFeatures(_GradeXDbContext);
            await SeedFacalities(_GradeXDbContext);
            await SeedSchoolStages(_GradeXDbContext);

        }
        catch (Exception ex)
        {
            if (retryForAvaiability < 10)
            {
                retryForAvaiability++;

                logger.LogError(ex, "EXCEPTION ERROR while migrating {DbContextName}", nameof(GradeXDbContext));

                await SeedData(_GradeXDbContext, contentRootPath, configuration, logger, retryForAvaiability);
            }
        }
    }
    private static async Task SeedCountriesAsync(GradeXDbContext _GradeXDbContext)
    {
        string countriesSeedDataAsJson = File.ReadAllText(
            Path.Combine("SeedData", "CountrySeedData.json")
        );

        var countries = JsonConvert.DeserializeObject<List<Domain.Entities.LookUps.LKCountries>>(countriesSeedDataAsJson);

        if (countries != null && countries.Any())
        {
            await _GradeXDbContext.Database.OpenConnectionAsync();
            try
            {
                if (!_GradeXDbContext.LKCountries.Any())
                {
                    _GradeXDbContext.AddRange(countries);
                    await _GradeXDbContext.SaveChangesAsync();
                }
            }
            finally
            {
                await _GradeXDbContext.Database.CloseConnectionAsync();
            }
        }
    }
    private static async Task SeedAcademicSystemsAsync(GradeXDbContext _GradeXDbContext)
    {
        string countriesSeedDataAsJson = File.ReadAllText(
            Path.Combine("SeedData", "AcademicSystemsSeedData.json")
        );

        var academicSubSystems = JsonConvert.DeserializeObject<List<Domain.Entities.Education.AcademicSubSystem>>(countriesSeedDataAsJson);

        if (academicSubSystems != null && academicSubSystems.Any())
        {
            await _GradeXDbContext.Database.OpenConnectionAsync();
            try
            {
                if (!_GradeXDbContext.AcademicSubSystems.Any())
                {
                    _GradeXDbContext.AddRange(academicSubSystems);
                    await _GradeXDbContext.SaveChangesAsync();
                }
            }
            finally
            {
                await _GradeXDbContext.Database.CloseConnectionAsync();
            }
        }
    }
    private static async Task SeedApplicationFeatures(GradeXDbContext _GradeXDbContext)
    {
        string ApplicationFeaturesDataAsJson = File.ReadAllText(
            Path.Combine("SeedData", "LKApplicationFeaturesSeedData.json")
        );

        var ApplicationFeatures = JsonConvert.DeserializeObject<List<Domain.Entities.LookUps.LKApplicationFeatures>>(ApplicationFeaturesDataAsJson);

        if (ApplicationFeatures != null && ApplicationFeatures.Any())
        {
            await _GradeXDbContext.Database.OpenConnectionAsync();
            try
            {
                if (!_GradeXDbContext.LKApplicationFeatures.Any())
                {
                    _GradeXDbContext.AddRange(ApplicationFeatures);
                    await _GradeXDbContext.SaveChangesAsync();
                }
            }
            finally
            {
                await _GradeXDbContext.Database.CloseConnectionAsync();
            }
        }
    }
    private static async Task SeedFacalities(GradeXDbContext _GradeXDbContext)
    {
        string facalitesDataAsJson = File.ReadAllText(
            Path.Combine("SeedData", "LKFacilitiesSeedData.json")
        );

        var facalities = JsonConvert.DeserializeObject<List<Domain.Entities.LookUps.LKFacilities>>(facalitesDataAsJson);

        if (facalities != null && facalities.Any())
        {
            await _GradeXDbContext.Database.OpenConnectionAsync();
            try
            {
                foreach (var facility in facalities)
                {
                    var existingFacility = await _GradeXDbContext.LKFacilities
                        .FirstOrDefaultAsync(f => f.ArabicName == facility.ArabicName);

                    if (existingFacility == null)
                    {
                        // لو مش موجود ضيفه
                        _GradeXDbContext.LKFacilities.Add(facility);
                    }
                    else
                    {
                        existingFacility.ArabicName = facility.ArabicName;
                        existingFacility.EnglishName = facility.EnglishName;
                        existingFacility.Description = facility.Description;
                        existingFacility.ImageUrl = facility.ImageUrl;
                    }
                }

                await _GradeXDbContext.SaveChangesAsync();
            }
            finally
            {
                await _GradeXDbContext.Database.CloseConnectionAsync();
            }
        }
    }
    private static async Task SeedSchoolStages(GradeXDbContext _GradeXDbContext)
    {
        string schoolStagesDataAsJson = File.ReadAllText(
            Path.Combine("SeedData", "LKSchoolStageSeedData.json")
        );

        var schoolStages = JsonConvert.DeserializeObject<List<Domain.Entities.LookUps.LKSchoolStage>>(schoolStagesDataAsJson);

        if (schoolStages != null && schoolStages.Any())
        {
            await _GradeXDbContext.Database.OpenConnectionAsync();
            try
            {
                foreach (var schoolStage in schoolStages)
                {
                    var existingschoolStage = await _GradeXDbContext.LKSchoolStages
                        .FirstOrDefaultAsync(f => f.ArabicName == schoolStage.ArabicName);

                    if (existingschoolStage == null)
                    {
                        // لو مش موجود ضيفه
                        _GradeXDbContext.LKSchoolStages.Add(schoolStage);
                    }
                    else
                    {
                        existingschoolStage.ArabicName = schoolStage.ArabicName;
                        existingschoolStage.EnglishName = schoolStage.EnglishName;
                    }
                }

                await _GradeXDbContext.SaveChangesAsync();
            }
            finally
            {
                await _GradeXDbContext.Database.CloseConnectionAsync();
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
