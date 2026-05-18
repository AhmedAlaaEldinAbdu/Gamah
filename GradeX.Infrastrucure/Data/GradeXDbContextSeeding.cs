using GradeX.Domain.Entities.LookUps;
using GradeX.Domain.Entities.UserManagement;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Text.RegularExpressions;

namespace GradeX.Infrastructure.Data;

public class GradeXDbContextSeeding
{
    public static async Task SeedData(GradeXDbContext _GradeXDbContext, string contentRootPath, IConfiguration configuration,
                                        ILogger<GradeXDbContextSeeding> logger, int? retry = 0)
    {
        int retryForAvaiability = retry.Value;
        try
        {
            await SeedPermissionAsync(_GradeXDbContext);
            await SeedCountriesAsync(_GradeXDbContext);
            await SeedSuperAdminAsync(_GradeXDbContext);
            await SeedAcademicSystemsAsync(_GradeXDbContext);
            await SeedApplicationFeatures(_GradeXDbContext);
            await SeedFacalities(_GradeXDbContext);
            await SeedLKAttachment(_GradeXDbContext);
            await SeedSchoolStages(_GradeXDbContext);
            await SeedLanguages(_GradeXDbContext);
            await SeedLanguageLevels(_GradeXDbContext);
            await SeedJobBenefits(_GradeXDbContext);
            await SeedAdministrativePositions(_GradeXDbContext);
            await SeedTeacherlevels(_GradeXDbContext);
            await SeedLKQualifications(_GradeXDbContext);
            await SeedPaymentMethod(_GradeXDbContext);
            await SeedDataMaterials(_GradeXDbContext);
            await SeedKSARegionsAndCitiesAsync(_GradeXDbContext);
            await SeedEGYRegionsAndCitiesAsync(_GradeXDbContext);
            await SeedKSAUniversitiesAsync(_GradeXDbContext);
            await SeedEGYUniversitiesAsync(_GradeXDbContext);
            await SeedOtherCountriesUniversitiesAsync(_GradeXDbContext);
            await SeedSchool(_GradeXDbContext);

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
    private static async Task SeedPermissionAsync(GradeXDbContext _GradeXDbContext)
    {
        string countriesSeedDataAsJson = File.ReadAllText(
            Path.Combine("SeedData", "PermissionSeedData.json")
        );

        var countries = JsonConvert.DeserializeObject<List<Domain.Entities.UserManagement.Permission>>(countriesSeedDataAsJson);

        if (countries != null && countries.Any())
        {
            await _GradeXDbContext.Database.OpenConnectionAsync();
            try
            {
                if (!_GradeXDbContext.Permissions.Any())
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

                    if (existingFacility == null )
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
            catch(Exception ex)
            {
                throw ex;
            }
            finally
            {
                await _GradeXDbContext.Database.CloseConnectionAsync();
            }
            
        }
    }

    private static async Task SeedLKAttachment(GradeXDbContext _GradeXDbContext)
    {
        string LKAttachmentsDataAsJson = File.ReadAllText(
            Path.Combine("SeedData", "LKAttachmentSeedData.json")
        );

        var LKAttachments = JsonConvert.DeserializeObject<List<Domain.Entities.LookUps.LKAttachment>>(LKAttachmentsDataAsJson);
        if (LKAttachments != null && LKAttachments.Any())
        {
            await _GradeXDbContext.Database.OpenConnectionAsync();
            try
            {
                if (!_GradeXDbContext.LKAttachments.Any())
                {
                    _GradeXDbContext.AddRange(LKAttachments);
                    await _GradeXDbContext.SaveChangesAsync();
                }

            }
            catch (Exception ex)
            {
                throw ex;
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
        var entityDataAsJson = await File.ReadAllTextAsync(
            Path.Combine("SeedData", "LKQualificationSeedData.json")
        );

        // شيل الـ comments عشان JSON مش بيدعمها
        var cleanJson = Regex.Replace(entityDataAsJson, @"//.*", "");

        var entities = JsonConvert.DeserializeObject<List<Domain.Entities.LookUps.LKQualification>>(cleanJson);

        if (entities != null && entities.Any())
        {
            await _GradeXDbContext.Database.OpenConnectionAsync();
            try
            {
                foreach (var entity in entities)
                {
                    var existingEntity = await _GradeXDbContext.LKQualifications
                          .FirstOrDefaultAsync(f => f.Id == entity.Id);

                    if (existingEntity == null)
                        _GradeXDbContext.LKQualifications.Add(entity);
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
    private static async Task SeedKSARegionsAndCitiesAsync(GradeXDbContext context)
    {
        // -------------------------
        // 1️⃣ تأكد وجود الدولة KSA
        // -------------------------
        var country = await context.LKCountries
            .FirstOrDefaultAsync(c => c.CountryCode == "KSA");

        if (country == null)
            return;

        // -------------------------
        // 2️⃣ Seed Regions
        // -------------------------
        var regionsJsonPath = Path.Combine("SeedData", "RegionsSeedDataKSA.json");
        if (!File.Exists(regionsJsonPath))
        {
            Console.WriteLine("Regions JSON not found!");
            return;
        }

        var regionsJson = await File.ReadAllTextAsync(regionsJsonPath);
        var regions = JsonConvert.DeserializeObject<List<Domain.Entities.LookUps.City.Region>>(regionsJson);

        if (regions == null || !regions.Any())
        {
            Console.WriteLine("No regions found in JSON");
            return;
        }

        foreach (var region in regions)
        {
            var existingRegion = await context.Regions
                .FirstOrDefaultAsync(r => r.Id == region.Id);

            if (existingRegion == null)
            {
                context.Regions.Add(new Domain.Entities.LookUps.City.Region
                {
                    Id = region.Id,
                    ArabicName = region.ArabicName,
                    EnglishName = region.EnglishName,
                    LKCountryId = country.Id,
                    CountryCode = country.CountryCode
                });
                Console.WriteLine($"Added region: {region.EnglishName}");
            }
            else
            {
                // تحديث إذا الاسم مختلف
                if (existingRegion.ArabicName != region.ArabicName ||
                    existingRegion.EnglishName != region.EnglishName)
                {
                    existingRegion.ArabicName = region.ArabicName;
                    existingRegion.EnglishName = region.EnglishName;
                    existingRegion.LKCountryId = country.Id;
                    existingRegion.CountryCode = country.CountryCode;
                    Console.WriteLine($"Updated region: {region.EnglishName}");
                }
            }
        }

        await context.SaveChangesAsync();

        // -------------------------
        // 3️⃣ Seed Cities
        // -------------------------
        var citiesJsonPath = Path.Combine("SeedData", "CitySeedDataKSA.json");
        if (!File.Exists(citiesJsonPath))
        {
            Console.WriteLine("Cities JSON not found!");
            return;
        }

        var citiesJson = await File.ReadAllTextAsync(citiesJsonPath);
        var cities = JsonConvert.DeserializeObject<List<Domain.Entities.LookUps.City.City>>(citiesJson);

        if (cities == null || !cities.Any())
        {
            Console.WriteLine("No cities found in JSON");
            return;
        }

        foreach (var city in cities)
        {
            // تأكد أن الريجون موجود
            var regionExists = await context.Regions.AnyAsync(r => r.Id == city.RegionId);
            if (!regionExists)
            {
                Console.WriteLine($"Region not found for city: {city.EnglishName}, skipping...");
                continue;
            }

            var existingCity = await context.Citys
                .FirstOrDefaultAsync(c => c.Id == city.Id);

            if (existingCity == null)
            {
                context.Citys.Add(new Domain.Entities.LookUps.City.City
                {
                    Id = city.Id,
                    ArabicName = city.ArabicName,
                    EnglishName = city.EnglishName,
                    RegionId = city.RegionId
                });
                Console.WriteLine($"Added city: {city.EnglishName}");
            }
            else
            {
                if (existingCity.ArabicName != city.ArabicName ||
                    existingCity.EnglishName != city.EnglishName)
                {
                    existingCity.ArabicName = city.ArabicName;
                    existingCity.EnglishName = city.EnglishName;
                    existingCity.RegionId = city.RegionId;
                    Console.WriteLine($"Updated city: {city.EnglishName}");
                }
            }
        }

        await context.SaveChangesAsync();
        Console.WriteLine("Seeding Regions and Cities finished!");
    }
    private static async Task SeedEGYRegionsAndCitiesAsync(GradeXDbContext context)
    {
        // -------------------------
        // 1️⃣ تأكد وجود الدولة EGY
        // -------------------------
        var country = await context.LKCountries
            .FirstOrDefaultAsync(c => c.CountryCode == "EGY");

        if (country == null)
            return;

        // -------------------------
        // 2️⃣ Seed Regions
        // -------------------------
        var regionsJsonPath = Path.Combine("SeedData", "RegionsSeedDataEGY.json");
        if (!File.Exists(regionsJsonPath))
        {
            Console.WriteLine("Regions JSON not found!");
            return;
        }

        var regionsJson = await File.ReadAllTextAsync(regionsJsonPath);
        var regions = JsonConvert.DeserializeObject<List<Domain.Entities.LookUps.City.Region>>(regionsJson);

        if (regions == null || !regions.Any())
        {
            Console.WriteLine("No regions found in JSON");
            return;
        }

        foreach (var region in regions)
        {
            var existingRegion = await context.Regions
                .FirstOrDefaultAsync(r => r.Id == region.Id);

            if (existingRegion == null)
            {
                context.Regions.Add(new Domain.Entities.LookUps.City.Region
                {
                    Id = region.Id,
                    ArabicName = region.ArabicName,
                    EnglishName = region.EnglishName,
                    LKCountryId = country.Id,
                    CountryCode = country.CountryCode
                });
                Console.WriteLine($"Added region: {region.EnglishName}");
            }
            else
            {
                // تحديث إذا الاسم مختلف
                if (existingRegion.ArabicName != region.ArabicName ||
                    existingRegion.EnglishName != region.EnglishName)
                {
                    existingRegion.ArabicName = region.ArabicName;
                    existingRegion.EnglishName = region.EnglishName;
                    existingRegion.LKCountryId = country.Id;
                    existingRegion.CountryCode = country.CountryCode;
                    Console.WriteLine($"Updated region: {region.EnglishName}");
                }
            }
        }

        await context.SaveChangesAsync();

        // -------------------------
        // 3️⃣ Seed Cities
        // -------------------------
        var citiesJsonPath = Path.Combine("SeedData", "CitySeedDataEGY.json");
        if (!File.Exists(citiesJsonPath))
        {
            Console.WriteLine("Cities JSON not found!");
            return;
        }

        var citiesJson = await File.ReadAllTextAsync(citiesJsonPath);
        var cities = JsonConvert.DeserializeObject<List<Domain.Entities.LookUps.City.City>>(citiesJson);

        if (cities == null || !cities.Any())
        {
            Console.WriteLine("No cities found in JSON");
            return;
        }

        foreach (var city in cities)
        {
            // تأكد أن الريجون موجود
            var regionExists = await context.Regions.AnyAsync(r => r.Id == city.RegionId);
            if (!regionExists)
            {
                Console.WriteLine($"Region not found for city: {city.EnglishName}, skipping...");
                continue;
            }

            var existingCity = await context.Citys
                .FirstOrDefaultAsync(c => c.Id == city.Id);

            if (existingCity == null)
            {
                context.Citys.Add(new Domain.Entities.LookUps.City.City
                {
                    Id = city.Id,
                    ArabicName = city.ArabicName,
                    EnglishName = city.EnglishName,
                    RegionId = city.RegionId
                });
                Console.WriteLine($"Added city: {city.EnglishName}");
            }
            else
            {
                if (existingCity.ArabicName != city.ArabicName ||
                    existingCity.EnglishName != city.EnglishName)
                {
                    existingCity.ArabicName = city.ArabicName;
                    existingCity.EnglishName = city.EnglishName;
                    existingCity.RegionId = city.RegionId;
                    Console.WriteLine($"Updated city: {city.EnglishName}");
                }
            }
        }

        await context.SaveChangesAsync();
        Console.WriteLine("Seeding Regions and Cities finished!");
    }
    private static async Task SeedKSAUniversitiesAsync(GradeXDbContext context)
    {
        // -------------------------
        // 1️⃣ تأكد وجود الدولة KSA
        // -------------------------
        var country = await context.LKCountries
            .FirstOrDefaultAsync(c => c.CountryCode == "KSA");

        if (country == null)
            return;

        // -------------------------
        // 2️⃣ Read Universities JSON
        // -------------------------
        var jsonPath = Path.Combine("SeedData", "LKUniversityKSASeedData.json");
        if (!File.Exists(jsonPath))
        {
            Console.WriteLine("KSA Universities JSON not found!");
            return;
        }

        var json = await File.ReadAllTextAsync(jsonPath);
        var universities = JsonConvert.DeserializeObject<List<LKUniversity>>(json);

        if (universities == null || !universities.Any())
            return;

        // -------------------------
        // 3️⃣ Seed Universities
        // -------------------------
        foreach (var uni in universities)
        {

            var existingUni = await context.LKUniversities
                .FirstOrDefaultAsync(u => u.Id == uni.Id);

            if (existingUni == null)
            {
                context.LKUniversities.Add(new LKUniversity
                {
                    Id = uni.Id,
                    ArabicName = uni.ArabicName,
                    EnglishName = uni.EnglishName,
                    CountryId = country.Id,
                    CoutryCode = country.CountryCode,
                    UniversityType = uni.UniversityType,
                    IsSeed = true
                });

                Console.WriteLine($"Added KSA University: {uni.EnglishName}");
            }
            else
            {
                existingUni.ArabicName = uni.ArabicName;
                existingUni.EnglishName = uni.EnglishName;
                existingUni.CountryId = country.Id;
                existingUni.CoutryCode = country.CountryCode;
                existingUni.UniversityType = uni.UniversityType;
                existingUni.IsSeed = true;

                Console.WriteLine($"Updated KSA University: {uni.EnglishName}");
            }
        }

        await context.SaveChangesAsync();
        Console.WriteLine("KSA Universities Seeding Finished");
    }
    private static async Task SeedEGYUniversitiesAsync(GradeXDbContext context)
    {
        var country = await context.LKCountries
            .FirstOrDefaultAsync(c => c.CountryCode == "EGY");

        if (country == null)
            return;

        var jsonPath = Path.Combine("SeedData", "LKUniversityEGYSeedData.json");
        if (!File.Exists(jsonPath))
            return;

        var json = await File.ReadAllTextAsync(jsonPath);

        // ظبط الاختلاف في اسم الـ property
        json = json.Replace("\"CountryCode\"", "\"CoutryCode\"");

        var universities = JsonConvert.DeserializeObject<List<LKUniversity>>(json);

        if (universities == null || !universities.Any())
            return;

        foreach (var uni in universities)
        {
            var existingUni = await context.LKUniversities
                .FirstOrDefaultAsync(u => u.Id == uni.Id);

            if (existingUni == null)
            {
                context.LKUniversities.Add(new LKUniversity
                {
                    Id = uni.Id,
                    ArabicName = uni.ArabicName,
                    EnglishName = uni.EnglishName,
                    CountryId = country.Id,
                    CoutryCode = country.CountryCode,
                    UniversityType = uni.UniversityType,
                    IsSeed = true
                });
            }
            else
            {
                existingUni.ArabicName = uni.ArabicName;
                existingUni.EnglishName = uni.EnglishName;
                existingUni.CountryId = country.Id;
                existingUni.CoutryCode = country.CountryCode;
                existingUni.UniversityType = uni.UniversityType;
                existingUni.IsSeed = true;
            }
        }

        await context.SaveChangesAsync();
        Console.WriteLine("EGY Universities Seeding Finished");
    }
    private static async Task SeedOtherCountriesUniversitiesAsync(GradeXDbContext context)
    {
        var jsonPath = Path.Combine("SeedData", "LKUniversitySeedData.json");
        if (!File.Exists(jsonPath))
        {
            Console.WriteLine("Other Universities JSON not found!");
            return;
        }

        var json = await File.ReadAllTextAsync(jsonPath);
        var universities = JsonConvert.DeserializeObject<List<LKUniversity>>(json);

        if (universities == null || !universities.Any())
            return;

        foreach (var uni in universities)
        {
            var country = await context.LKCountries
                .FirstOrDefaultAsync(c => c.CountryCode == uni.CoutryCode);

            if (country == null)
            {
                Console.WriteLine($"Country not found: {uni.CoutryCode}, skipping {uni.EnglishName}");
                continue;
            }

            var existingUni = await context.LKUniversities
                .FirstOrDefaultAsync(u => u.Id == uni.Id);

            if (existingUni == null)
            {
                context.LKUniversities.Add(new LKUniversity
                {
                    Id = uni.Id,
                    ArabicName = uni.ArabicName,
                    EnglishName = uni.EnglishName,
                    CountryId = country.Id,
                    CoutryCode = country.CountryCode,
                    UniversityType = uni.UniversityType,
                    IsSeed = true
                });
                Console.WriteLine($"Added University: {uni.EnglishName}");
            }
            else
            {
                existingUni.ArabicName = uni.ArabicName;
                existingUni.EnglishName = uni.EnglishName;
                existingUni.CountryId = country.Id;
                existingUni.CoutryCode = country.CountryCode;
                existingUni.UniversityType = uni.UniversityType;
                existingUni.IsSeed = true;
                Console.WriteLine($"Updated University: {uni.EnglishName}");
            }
        }

        await context.SaveChangesAsync();
        Console.WriteLine("Other Countries Universities Seeding Finished");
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
                    PhoneNumber = "01000000000",
                    Auth0Id = string.Empty,
                    CountryCode = "+2",
                    LKCountryId=Guid.Parse("d6778899-aabb-4667-e777-aaabbbccc007"),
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
    private static async Task SeedSchool(GradeXDbContext _GradeXDbContext)
    {
        string entityDataAsJson = File.ReadAllText(
            Path.Combine("SeedData", "Schools.json")
        );

        var entities = JsonConvert.DeserializeObject<List<Domain.Entities.School.School>>(entityDataAsJson);

        if (entities != null && entities.Any())
        {
            await _GradeXDbContext.Database.OpenConnectionAsync();
            try
            {
                if (!_GradeXDbContext.Schools.Any())
                {
                    _GradeXDbContext.AddRange(entities);
                    await _GradeXDbContext.SaveChangesAsync();
                }
            }
            finally
            {
                await _GradeXDbContext.Database.CloseConnectionAsync();
            }
        }
    }

}
