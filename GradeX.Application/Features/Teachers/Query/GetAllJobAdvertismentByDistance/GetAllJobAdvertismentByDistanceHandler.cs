using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Helpers;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GradeX.Application.Features.Teachers.Query.GetAllJobAdvertismentByDistance
{
    public class GetAllJobAdvertismentByDistanceHandler(
        IUnitOfWork _unitOfWork,
        ICurrentUser currentUser,
        UserManager<Domain.Entities.UserManagement.ApplicationUser> userManager)
        : IRequestHandler<GetAllJobAdvertismentByDistanceQuery,
            TeacherResponseResult<GetAllJobAdvertismentByDistanceResponse>>
    {
        public async Task<TeacherResponseResult<GetAllJobAdvertismentByDistanceResponse>> Handle(
            GetAllJobAdvertismentByDistanceQuery request,
            CancellationToken cancellationToken)
        {
            var lang = request.Language?.ToLower() ?? "ar";
            var nowUtc = DateTime.UtcNow;

            #region User Location
            double userLat, userLng;

            if (request.Latitude.HasValue && request.Longitude.HasValue)
            {
                userLat = request.Latitude.Value;
                userLng = request.Longitude.Value;
            }
            else
            {
                var user = await userManager.Users
                    .AsNoTracking()
                    .Where(x => x.Id == currentUser.Id.ToString())
                    .Select(x => new { x.Latitude, x.Longitude })
                    .FirstOrDefaultAsync(cancellationToken);

                if (user?.Latitude == null || user?.Longitude == null)
                    throw new NotFoundException("UserLocationNotFound");

                userLat = user.Latitude.Value;
                userLng = user.Longitude.Value;
            }
            #endregion

            var pageIndex = request.PageIndex <= 0 ? 1 : request.PageIndex;
            var pageSize = request.PageSize <= 0 ? 10 : request.PageSize;

            #region 0) Build JobAds query + APPLY ALL AD FILTERS
            var jobAdsQueryable = _unitOfWork.Repository<JobAdvertisement>()
                .GetAllAsNoTracking(j => j.AdvertisementEndDate >= nowUtc);

            // SearchName (على اسم الإعلان)
            if (!string.IsNullOrWhiteSpace(request.SearchName))
            {
                var term = request.SearchName.Trim();

                jobAdsQueryable = lang == "en"
                    ? jobAdsQueryable.Where(j => j.NameEn != null && EF.Functions.Like(j.NameEn, $"%{term}%"))
                    : jobAdsQueryable.Where(j => j.Name != null && EF.Functions.Like(j.Name, $"%{term}%"));
            }

            // Material
            if (request.MateralId.HasValue)
                jobAdsQueryable = jobAdsQueryable.Where(j => j.MaterialId == request.MateralId.Value);

            // QualificationType
            if (request.QualificationType.HasValue)
                jobAdsQueryable = jobAdsQueryable.Where(j => j.QualificationType == request.QualificationType.Value);

            // Gender
            if (request.Gender.HasValue)
                jobAdsQueryable = jobAdsQueryable.Where(j => j.TeacherGender == request.Gender.Value);

            // Experience
            if (request.MinExperience.HasValue)
                jobAdsQueryable = jobAdsQueryable.Where(j => j.YearsExperience >= request.MinExperience.Value);

            if (request.MaxExperience.HasValue)
                jobAdsQueryable = jobAdsQueryable.Where(j => j.YearsExperience <= request.MaxExperience.Value);

            // Nationality (عدّل الشرط حسب نوع الحقل عندك)
        
            if (request.NationalityId.HasValue)
            {
                var natId = request.NationalityId.Value;

                jobAdsQueryable = jobAdsQueryable.Where(j =>
                    !j.JobAdvertisementCountries.Any() ||
                    j.JobAdvertisementCountries.Any(c => c.LKCountryId == natId));
            }


            // School stages
            if (request.SchoolStageIds != null && request.SchoolStageIds.Count > 0)
            {
                jobAdsQueryable = jobAdsQueryable.Where(j =>
                    j.JobAdvertisementSchoolStage.Any(s => request.SchoolStageIds.Contains(s.LKSchoolStageId)));
            }

            // SubAcadmicSystemIds (عدّل اسم الـ navigation حسب الموديل عندك)
            if (request.SubAcadmicSystemIds != null && request.SubAcadmicSystemIds.Count > 0)
            {
                jobAdsQueryable = jobAdsQueryable.Where(j =>
                    j.SchoolBranches.School.AcademicSubSystemSchools
                        .Any(s => request.SubAcadmicSystemIds.Contains(s.AcademicSubSystemId)));
            }

            #endregion

            #region 1) BranchIds that have ACTIVE Ads (DB) after filters
            var branchIdsWithActiveAds = await jobAdsQueryable
                .Select(j => j.SchoolBranchesId)
                .Distinct()
                .ToListAsync(cancellationToken);

            if (branchIdsWithActiveAds.Count == 0)
            {
                return TeacherResponseResult<GetAllJobAdvertismentByDistanceResponse>.Success(
                    new GetAllJobAdvertismentByDistanceResponse
                    {
                        Schools = new List<GetAllJobAdvertismentByDistanceDto>(),
                        TotalItems = 0,
                        TotalPages = 0,
                        PageIndex = pageIndex,
                        PageSize = pageSize
                    },
                    "RETRIEVED_SUCCESSFULLY");
            }
            #endregion

            #region 2) Load ONLY accepted branches that have ads (DB) + branch filters (Address, SchoolGender)
            var branchesQuery = _unitOfWork.Repository<SchoolBranches>()
                .GetAllAsNoTracking(b =>
                    !b.IsDeleted &&
                    b.Latitude.HasValue &&
                    b.Longitude.HasValue &&
                    b.School.SchoolStatus == SchoolStatus.Accept &&
                    branchIdsWithActiveAds.Contains(b.Id));

            // SchoolGender
            if (request.SchoolGender.HasValue)
                branchesQuery = branchesQuery.Where(b => b.School.SchoolGender == request.SchoolGender.Value);

            // Address search (على بيانات الفرع)
            if (!string.IsNullOrWhiteSpace(request.Address))
            {
                var a = request.Address.Trim();
                branchesQuery = branchesQuery.Where(b =>
                    (b.City != null && EF.Functions.Like(b.City, $"%{a}%")) ||
                    (b.Neighborhood != null && EF.Functions.Like(b.Neighborhood, $"%{a}%")) ||
                    (b.Region != null && EF.Functions.Like(b.Region, $"%{a}%")) ||
                    (b.Street != null && EF.Functions.Like(b.Street, $"%{a}%")) ||
                    (b.Address != null && EF.Functions.Like(b.Address, $"%{a}%")));
            }

            var branches = await branchesQuery
                .Select(b => new
                {
                    b.Id,
                    b.City,
                    b.CodeSchoolCity,
                    b.Address,
                    b.Neighborhood,
                    b.Region,
                    b.Street,
                    b.Latitude,
                    b.Longitude,
                    SchoolName = lang == "en" ? b.School.NameEn : b.School.NameAr
                })
                .ToListAsync(cancellationToken);

            if (branches.Count == 0)
            {
                return TeacherResponseResult<GetAllJobAdvertismentByDistanceResponse>.Success(
                    new GetAllJobAdvertismentByDistanceResponse
                    {
                        Schools = new List<GetAllJobAdvertismentByDistanceDto>(),
                        TotalItems = 0,
                        TotalPages = 0,
                        PageIndex = pageIndex,
                        PageSize = pageSize
                    },
                    "RETRIEVED_SUCCESSFULLY");
            }
            #endregion

            #region 3) Distance (IN MEMORY)
            var branchesWithDistance = branches
                .Select(b => new
                {
                    Branch = b,
                    DistanceKm = DistanceHelpers.CalculateDistance(
                        userLat, userLng,
                        b.Latitude!.Value, b.Longitude!.Value)
                })
                .ToDictionary(x => x.Branch.Id);
            #endregion

            #region 4) Order + Pagination by BRANCH (Distance)
            var orderedBranchIds = request.IsNearset
                ? branchesWithDistance.OrderBy(x => x.Value.DistanceKm).Select(x => x.Key)
                : branchesWithDistance.OrderByDescending(x => x.Value.DistanceKm).Select(x => x.Key);

            var totalItems = branchesWithDistance.Count;
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            var pagedBranchIds = orderedBranchIds
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToList();
            #endregion

            #region 5) Load JobAds for paged branches only (DB) - reuse same jobAdsQueryable filters
            var jobAdsFromDb = await jobAdsQueryable
                .Where(j => pagedBranchIds.Contains(j.SchoolBranchesId))
                .Include(j => j.LKAdministrativePosition)
                .Include(j => j.LKTeacherLevel)
                .Include(j => j.Material)
                .Include(j => j.JobAdvertismentTechnicalSkills).ThenInclude(t => t.TechnicalApp)
                .Include(j => j.JobAdvertismentPersonalSkills).ThenInclude(p => p.PersonalSkills)
                .Include(j => j.JobAdvertisementCountries).ThenInclude(c => c.LKCountries)
                .Include(j => j.JobAdvertisementQualifications).ThenInclude(q => q.LKQualification)
                .Include(j => j.JobAdvertisementSchoolStage).ThenInclude(s => s.LKSchoolStage)
                .Include(j => j.JobAdvertisementLKJobBenefit).ThenInclude(b => b.LKJobBenefit)
                .Include(j => j.JobAdvertismentMaterials).ThenInclude(m => m.Material)
                .Include(j => j.JobAdvertisementLanguages).ThenInclude(l => l.LKLanguage)
                .Include(j => j.JobAdvertisementLanguages).ThenInclude(l => l.LKLanguageLevel)
                .AsSplitQuery()
                .ToListAsync(cancellationToken);
            #endregion

            #region 6) Build DTO (Grouped by Branch)
            var items = pagedBranchIds
                .Select(branchId =>
                {
                    var branchInfo = branchesWithDistance[branchId];

                    var branchJobAdsQuery = jobAdsFromDb
                        .Where(j => j.SchoolBranchesId == branchId);

                    // IsLatestDate => ترتيب الإعلانات داخل الفرع
                    var branchJobAds = request.IsLatestDate
                        ? branchJobAdsQuery.OrderByDescending(j => j.AdvertisementStartDate).ToList()
                        : branchJobAdsQuery.ToList();

                    return new GetAllJobAdvertismentByDistanceDto
                    {
                        SchoolBranchId = branchId,
                        SchoolName = branchInfo.Branch.SchoolName ?? "",
                        City = branchInfo.Branch.City,
                        CodeSchoolCity = branchInfo.Branch.CodeSchoolCity,
                        Neighborhood = branchInfo.Branch.Neighborhood,
                        Region = branchInfo.Branch.Region,
                        Street = branchInfo.Branch.Street,
                        Address = branchInfo.Branch.Address ?? "",
                        Latitude = branchInfo.Branch.Latitude,
                        Longitude = branchInfo.Branch.Longitude,
                        DistanceKm = branchInfo.DistanceKm,

                        JobAdvertisments = branchJobAds.Select(j => new GetAllJobAdvertismentByBranchDto
                        {
                            Id = j.Id,
                            Name = lang == "en" ? j.NameEn : j.Name ?? "",
                            QualificationType = j.QualificationType,

                            LKAdministrativePositionId = j.LKAdministrativePositionId ?? Guid.Empty,
                            LKAdministrativePositionName = lang == "en"
                                ? j.LKAdministrativePosition?.EnglishName ?? ""
                                : j.LKAdministrativePosition?.ArabicName ?? "",

                            LKTeacherLevelId = j.LKTeacherLevelId ?? Guid.Empty,
                            LKTeacherLevelName = lang == "en"
                                ? j.LKTeacherLevel?.EnglishName ?? ""
                                : j.LKTeacherLevel?.ArabicName ?? "",

                            Salary = j.Salary,
                            MinimumSalary = j.MinimumSalary ?? 0,
                            MaximumSalary = j.MaximumSalary ?? 0,
                            WorkShedule = j.WorkShedule,
                            WorkStartTime = j.WorkStartTime,
                            WorkEndTime = j.WorkEndTime,
                            TeacherGender = j.TeacherGender,
                            YearsExperience = j.YearsExperience,
                            NoticePeriod = j.NoticePeriod,
                            NoticePeriodDate = j.NoticePeriodDate,
                            Nationality = j.Nationality,

                            MaterialId = j.MaterialId,
                            MaterialName = lang == "en"
                                ? j.Material?.NameEn ?? ""
                                : j.Material?.Name ?? "",

                            JobDescription = lang == "en" ? j.JobDescriptionEn : j.JobDescription,
                            JobResponsibilities = lang == "en" ? j.JobResponsibilitiesEn : j.JobResponsibilities,

                            AdvertisementStartDate = j.AdvertisementStartDate,
                            AdvertisementEndDate = j.AdvertisementEndDate,

                            JobAdvertismentTechnicalSkillsDto = j.JobAdvertismentTechnicalSkills?
                                .Select(t => new GetAllJobAdvertismentTechnicalSkillsByDistanceDto
                                {
                                    Id = t.Id,
                                    TechnicalAppId = t.TechnicalAppId,
                                    TechnicalAppName = t.TechnicalApp?.Name ?? ""
                                }).ToList() ?? new List<GetAllJobAdvertismentTechnicalSkillsByDistanceDto>(),

                            JobAdvertismentPersonalSkillsDto = j.JobAdvertismentPersonalSkills?
                                .Select(p => new GetAllJobAdvertismentPersonalSkillsByDistanceDto
                                {
                                    Id = p.Id,
                                    PersonalSkillId = p.PersonalSkillsId,
                                    PersonalSkillName = lang == "en"
                                        ? p.PersonalSkills.NameEn
                                        : p.PersonalSkills.Name
                                }).ToList() ?? new List<GetAllJobAdvertismentPersonalSkillsByDistanceDto>(),

                            JobAdvertisementCountryDto = j.JobAdvertisementCountries?
                                .Select(c => new GetAllJobAdvertisementCountryByDistanceDto
                                {
                                    Id = c.Id,
                                    LKCountryId = c.LKCountryId,
                                    LKCountryName = lang == "en"
                                        ? c.LKCountries.EnglishName
                                        : c.LKCountries.ArabicName
                                }).ToList() ?? new List<GetAllJobAdvertisementCountryByDistanceDto>(),

                            JobAdvertisementQualificationDto = j.JobAdvertisementQualifications?
                                .Select(q => new GetAllJobAdvertisementQualificationByDistanceDto
                                {
                                    Id = q.Id,
                                    LKQualificationId = q.LKQualificationId,
                                    LKQualificationName = lang == "en"
                                        ? q.LKQualification.EnglishName
                                        : q.LKQualification.ArabicName
                                }).ToList() ?? new List<GetAllJobAdvertisementQualificationByDistanceDto>(),

                            JobAdvertisementSchoolStageDto = j.JobAdvertisementSchoolStage?
                                .Select(s => new GetAllJobAdvertisementSchoolStageByDistanceDto
                                {
                                    Id = s.Id,
                                    LKSchoolStageId = s.LKSchoolStageId,
                                    LKSchoolStageName = lang == "en"
                                        ? s.LKSchoolStage.EnglishName
                                        : s.LKSchoolStage.ArabicName
                                }).ToList() ?? new List<GetAllJobAdvertisementSchoolStageByDistanceDto>(),

                            JobAdvertisementJobBenefitDto = j.JobAdvertisementLKJobBenefit?
                                .Select(b => new GetAllJobAdvertisementJobBenefitByDistanceDto
                                {
                                    Id = b.Id,
                                    LKJobBenefitId = b.LKJobBenefitId,
                                    LKJobBenefitName = lang == "en"
                                        ? b.LKJobBenefit.EnglishName
                                        : b.LKJobBenefit.ArabicName
                                }).ToList() ?? new List<GetAllJobAdvertisementJobBenefitByDistanceDto>(),

                            JobAdvertismentMaterialDto = j.JobAdvertismentMaterials?
                                .Select(m => new GetAllJobAdvertismentMaterialByDistanceDto
                                {
                                    Id = m.Id,
                                    MaterialId = m.MaterialId,
                                    MaterialName = lang == "en"
                                        ? m.Material.NameEn
                                        : m.Material.Name
                                }).ToList() ?? new List<GetAllJobAdvertismentMaterialByDistanceDto>(),

                            JobAdvertisementLanguageDto = j.JobAdvertisementLanguages?
                                .Select(l => new GetAllJobAdvertisementLanguageByDistanceDto
                                {
                                    Id = l.Id,
                                    LKLanguageId = l.LKLanguageId,
                                    LKLanguageName = lang == "en"
                                        ? l.LKLanguage.EnglishName
                                        : l.LKLanguage.ArabicName,
                                    LKLanguageLevelId = l.LKLanguageLevelId,
                                    LKLanguageLevelName = lang == "en"
                                        ? l.LKLanguageLevel.EnglishName
                                        : l.LKLanguageLevel.ArabicName
                                }).ToList() ?? new List<GetAllJobAdvertisementLanguageByDistanceDto>()
                        }).ToList()
                    };
                })
                .ToList();
            #endregion

            return TeacherResponseResult<GetAllJobAdvertismentByDistanceResponse>.Success(
                new GetAllJobAdvertismentByDistanceResponse
                {
                    Schools = items,
                    TotalItems = totalItems,
                    TotalPages = totalPages,
                    PageIndex = pageIndex,
                    PageSize = pageSize
                },
                "RETRIEVED_SUCCESSFULLY");
        }
    }
}
