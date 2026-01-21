using GradeX.Domain.Entities.UserManagement;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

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
            await SeedLanguages(_GradeXDbContext);
            await SeedLanguageLevels(_GradeXDbContext);
            await SeedJobBenefits(_GradeXDbContext);
            await SeedAdministrativePositions(_GradeXDbContext);
            await SeedTeacherlevels(_GradeXDbContext);
            await SeedLKQualifications(_GradeXDbContext);
            await SeedPaymentMethod(_GradeXDbContext);
            await SeedDataMaterials(_GradeXDbContext);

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
    private static async Task SeedLanguages(GradeXDbContext _GradeXDbContext)
    {
        string entityDataAsJson = File.ReadAllText(
            Path.Combine("SeedData", "LKLanguagesSeedData.json")
        );

        var entities = JsonConvert.DeserializeObject<List<Domain.Entities.LookUps.LKLanguage>>(entityDataAsJson);

        if (entities != null && entities.Any())
        {
            await _GradeXDbContext.Database.OpenConnectionAsync();
            try
            {
                foreach (var entity in entities)
                {
                    var existingEntity = await _GradeXDbContext.LKLanguages
                        .FirstOrDefaultAsync(f => f.ArabicName == entity.ArabicName);

                    if (existingEntity == null)
                    {
                        // لو مش موجود ضيفه
                        _GradeXDbContext.LKLanguages.Add(entity);
                    }
                    else
                    {
                        existingEntity.ArabicName = entity.ArabicName;
                        existingEntity.EnglishName = entity.EnglishName;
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
    private static async Task SeedLanguageLevels(GradeXDbContext _GradeXDbContext)
    {
        string entityDataAsJson = File.ReadAllText(
            Path.Combine("SeedData", "LKLanguageLevelSeedData.json")
        );

        var entities = JsonConvert.DeserializeObject<List<Domain.Entities.LookUps.LKLevel>>(entityDataAsJson);

        if (entities != null && entities.Any())
        {
            await _GradeXDbContext.Database.OpenConnectionAsync();
            try
            {
                foreach (var entity in entities)
                {
                    var existingEntity = await _GradeXDbContext.LKLanguageLevels
                        .FirstOrDefaultAsync(f => f.ArabicName == entity.ArabicName);

                    if (existingEntity == null)
                    {
                        // لو مش موجود ضيفه
                        _GradeXDbContext.LKLanguageLevels.Add(entity);
                    }
                    else
                    {
                        existingEntity.ArabicName = entity.ArabicName;
                        existingEntity.EnglishName = entity.EnglishName;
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
    private static async Task SeedJobBenefits(GradeXDbContext _GradeXDbContext)
    {
        string entityDataAsJson = File.ReadAllText(
            Path.Combine("SeedData", "LKJobBenefitSeedData.json")
        );

        var entities = JsonConvert.DeserializeObject<List<Domain.Entities.LookUps.LKJobBenefit>>(entityDataAsJson);

        if (entities != null && entities.Any())
        {
            await _GradeXDbContext.Database.OpenConnectionAsync();
            try
            {
                foreach (var entity in entities)
                {
                    var existingEntity = await _GradeXDbContext.LKJobBenefits
                        .FirstOrDefaultAsync(f => f.ArabicName == entity.ArabicName);

                    if (existingEntity == null)
                    {
                        // لو مش موجود ضيفه
                        _GradeXDbContext.LKJobBenefits.Add(entity);
                    }
                    else
                    {
                        existingEntity.ArabicName = entity.ArabicName;
                        existingEntity.EnglishName = entity.EnglishName;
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
    private static async Task SeedAdministrativePositions(GradeXDbContext _GradeXDbContext)
    {
        string entityDataAsJson = File.ReadAllText(
            Path.Combine("SeedData", "LKAdministrativePositionSeedData.json")
        );

        var entities = JsonConvert.DeserializeObject<List<Domain.Entities.LookUps.LKAdministrativePosition>>(entityDataAsJson);

        if (entities != null && entities.Any())
        {
            await _GradeXDbContext.Database.OpenConnectionAsync();
            try
            {
                foreach (var entity in entities)
                {
                    var existingEntity = await _GradeXDbContext.LKAdministrativePositions
                        .FirstOrDefaultAsync(f => f.ArabicName == entity.ArabicName);

                    if (existingEntity == null)
                    {
                        // لو مش موجود ضيفه
                        _GradeXDbContext.LKAdministrativePositions.Add(entity);
                    }
                    else
                    {
                        existingEntity.ArabicName = entity.ArabicName;
                        existingEntity.EnglishName = entity.EnglishName;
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
    private static async Task SeedTeacherlevels(GradeXDbContext _GradeXDbContext)
    {
        string entityDataAsJson = File.ReadAllText(
            Path.Combine("SeedData", "LKTeacherLevelSeedData.json")
        );

        var entities = JsonConvert.DeserializeObject<List<Domain.Entities.LookUps.LKTeacherLevel>>(entityDataAsJson);

        if (entities != null && entities.Any())
        {
            await _GradeXDbContext.Database.OpenConnectionAsync();
            try
            {
                foreach (var entity in entities)
                {
                    var existingEntity = await _GradeXDbContext.LKTeacherLevels
                        .FirstOrDefaultAsync(f => f.ArabicName == entity.ArabicName);

                    if (existingEntity == null)
                    {
                        // لو مش موجود ضيفه
                        _GradeXDbContext.LKTeacherLevels.Add(entity);
                    }
                    else
                    {
                        existingEntity.ArabicName = entity.ArabicName;
                        existingEntity.EnglishName = entity.EnglishName;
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
    private static async Task SeedLKQualifications(GradeXDbContext _GradeXDbContext)
    {
        string entityDataAsJson = File.ReadAllText(
            Path.Combine("SeedData", "LKQualificationSeedData.json")
        );

        var entities = JsonConvert.DeserializeObject<List<Domain.Entities.LookUps.LKQualification>>(entityDataAsJson);

        if (entities != null && entities.Any())
        {
            await _GradeXDbContext.Database.OpenConnectionAsync();
            try
            {
                foreach (var entity in entities)
                {
                    var existingEntity = await _GradeXDbContext.LKQualifications
                        .FirstOrDefaultAsync(f => f.ArabicName == entity.ArabicName);

                    if (existingEntity == null)
                    {
                        // لو مش موجود ضيفه
                        _GradeXDbContext.LKQualifications.Add(entity);
                    }
                    else
                    {
                        existingEntity.ArabicName = entity.ArabicName;
                        existingEntity.EnglishName = entity.EnglishName;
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
    private static async Task SeedDataMaterials(GradeXDbContext context)
    {
        var jsonPath = Path.Combine("SeedData", "MaterialSeedData.json");

        if (!File.Exists(jsonPath))
            return;

        var entityDataAsJson = await File.ReadAllTextAsync(jsonPath);

        var entities = JsonConvert
            .DeserializeObject<List<Domain.Entities.Education.Material>>(entityDataAsJson);

        if (entities == null || !entities.Any())
            return;

        foreach (var entity in entities)
        {
            var existingMaterial = await context.Materials
                .FirstOrDefaultAsync(m => m.Id == entity.Id);

            if (existingMaterial == null)
            {
                context.Materials.Add(new Domain.Entities.Education.Material
                {
                    Id = entity.Id,
                    Name = entity.Name,
                    NameEn = entity.NameEn,
                    MaterialLevel = entity.MaterialLevel,
                    IsSeed = true
                });
            }
            else
            {
                existingMaterial.IsSeed = true;
                existingMaterial.Name = entity.Name;
                existingMaterial.NameEn = entity.NameEn;
                existingMaterial.MaterialLevel = entity.MaterialLevel;
            }
        }

        await context.SaveChangesAsync();
    }
    public static async Task SeedSuperAdminAsync(GradeXDbContext context)
    {
        try
        {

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
        }
        catch (Exception ex)
        {
            throw ex;

        }



    }
    private static async Task SeedPaymentMethod(GradeXDbContext _GradeXDbContext)
    {
        string entityDataAsJson = File.ReadAllText(
            Path.Combine("SeedData", "LKPaymentMethodSeedData.json")
        );

        var entities = JsonConvert.DeserializeObject<List<Domain.Entities.LookUps.LKPaymentMethod>>(entityDataAsJson);

        if (entities != null && entities.Any())
        {
            await _GradeXDbContext.Database.OpenConnectionAsync();
            try
            {
                foreach (var entity in entities)
                {
                    var existingEntity = await _GradeXDbContext.LKPaymentMethods
                        .FirstOrDefaultAsync(f => f.ArabicName == entity.ArabicName);

                    if (existingEntity == null)
                    {
                        // لو مش موجود ضيفه
                        _GradeXDbContext.LKPaymentMethods.Add(entity);
                    }
                    else
                    {
                        existingEntity.ArabicName = entity.ArabicName;
                        existingEntity.EnglishName = entity.EnglishName;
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
}
