using GradeX.Application.Common.Response.Exceptions;
using Microsoft.AspNetCore.Identity;

namespace GradeX.Application.Features.Teachers.JobAdvertisement.Query.GetAllJobAdvertismentByDistance
{
    public class GetAllJobAdvertismentByDistanceHandler(
        IUnitOfWork _unitOfWork,
        ICurrentUser currentUser,
        ICurrentLanguage _currentLanguage,
        UserManager<Domain.Entities.UserManagement.ApplicationUser> userManager,
        ICurrentUser _currentUser, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetAllJobAdvertismentByDistanceQuery,
            TeacherResponseResult<GetAllJobAdvertismentByDistanceResponse>>
    {
        public async Task<TeacherResponseResult<GetAllJobAdvertismentByDistanceResponse>> Handle(
            GetAllJobAdvertismentByDistanceQuery request,
            CancellationToken cancellationToken)
        {
            var lang = _currentLanguage.Language;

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
                    throw new NotFoundException(_localizer["USER_LOCATION_NOT_FOUND"]);

                userLat = user.Latitude.Value;
                userLng = user.Longitude.Value;
            }
            #endregion

            var teacher = await _unitOfWork
            .Repository<Teacher>()
            .GetAllAsNoTracking(t => t.UserId == currentUser.Id.ToString())
            .FirstOrDefaultAsync(cancellationToken);

            if (teacher == null)
                throw new NotFoundException(_localizer["TEACHER_NOT_FOUND"]);

            var favoriteJobIds = await _unitOfWork
                .Repository<TeacherFavoriteJobAdvertisement>()
                .GetAllAsNoTracking(f => f.TeacherId == teacher.Id)
                .Select(f => f.JobAdvertisementId)
                .ToListAsync(cancellationToken);



            var pageIndex = request.PageIndex <= 0 ? 1 : request.PageIndex;
            var pageSize = request.PageSize <= 0 ? 10 : request.PageSize;

            #region 0) Build JobAds query + APPLY ALL AD FILTERS
            var jobAdsQueryable = _unitOfWork.Repository<Domain.Entities.School.JobAdvertisement>()
                .GetAllAsNoTracking(j => j.AdvertisementEndDate >= nowUtc);

            //Favorite
            if (request.IsFavorite == true)
            {
                jobAdsQueryable = jobAdsQueryable
                    .Where(j => favoriteJobIds.Contains(j.Id));
            }

            //سيرش على اسم الإعلان او اسم المدرسة
            var term = request.SearchName?.Trim();

            if (!string.IsNullOrWhiteSpace(term))
            {
                if (lang == AppLanguage.Arabic)
                {
                    jobAdsQueryable = jobAdsQueryable.Where(j =>
                        EF.Functions.Like(j.Name ?? "", $"%{term}%") ||
                        EF.Functions.Like(j.SchoolBranches.School.NameAr ?? "", $"%{term}%"));
                }
                else
                {
                    jobAdsQueryable = jobAdsQueryable.Where(j =>
                        EF.Functions.Like(j.NameEn ?? "", $"%{term}%") ||
                        EF.Functions.Like(j.SchoolBranches.School.NameEn ?? "", $"%{term}%"));
                }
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

            // Nationality 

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

            // SubAcadmicSystemIds 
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


            var branches = await branchesQuery
                .Select(b => new
                {
                    b.Id,
                    b.City,
                    b.School.SchoolGender,
                    AcademicSubSystems = b.School.AcademicSubSystemSchools
                        .Select(a => new
                        {
                            a.AcademicSubSystemId,
                            Name = lang.Localize(a.AcademicSubSystem.NameAr, a.AcademicSubSystem.NameEn)
                        }).ToList(),
                    b.CodeSchoolCity,
                    b.Address,
                    b.Neighborhood,
                    b.Region,
                    b.Street,
                    b.Latitude,
                    b.Longitude,
                    SchoolName = lang.Localize(b.School.NameAr, b.School.NameEn),
                    SchoolImageAttachments = b.School.SchoolBranches
                    .Where(sb => sb.Id == b.Id)
                    .SelectMany(sb => sb.SchoolAttacments)
                    .Select(att => new GetAllJobAdvertismentByBranchSchoolAttachmentDto
                    {
                        Id = att.Id,
                        AttachmentFile = att.FileUrl
                    })
                    .ToList()
                })
                .ToListAsync(cancellationToken);


            #endregion

            #region 3) Distance (IN MEMORY)
            var distanceSetting = _unitOfWork
                .Repository<Domain.Entities.SystemSetting>()
                .GetAllAsNoTracking(x => true)
                .Select(x => x.SchoolDistance)
                .FirstOrDefault();

            var branchesWithDistance = branches
            .Select(b => new
            {
                Branch = b,
                DistanceKm = DistanceHelpers.CalculateDistance(
                    userLat, userLng,
                    b.Latitude!.Value, b.Longitude!.Value)
            })
            .ToDictionary(x => x.Branch.Id)
            //.Where(x => x.Value.DistanceKm <= distanceSetting)
            .ToDictionary(x => x.Key, x => x.Value);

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

                    var branchFavorites = _unitOfWork
                    .Repository<TeacherFavoriteJobAdvertisement>()
                    .GetAllAsNoTracking(f => f.TeacherId == teacher.Id &&
                                              branchJobAds.Select(j => j.Id).Contains(f.JobAdvertisementId))
                    .ToList();

                    return new GetAllJobAdvertismentByDistanceDto
                    {
                        IsFavorite = branchJobAds.Any(j => favoriteJobIds.Contains(j.Id)),
                        SchoolBranchId = branchId,
                        SchoolName = branchInfo.Branch.SchoolName ?? "",
                        SchoolImageAttacments = branchInfo.Branch.SchoolImageAttachments,
                        SchoolGender = branchInfo.Branch.SchoolGender,
                        SubAcadmicSystems = branchInfo.Branch.AcademicSubSystems
                        .Select(s => new GetJobAdvertismentByDistanceSubAcadmicSystemDto
                        {
                            SubAcadmicSystemId = s.AcademicSubSystemId,
                            Name = s.Name
                        })
                        .ToList(),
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
                            Name = lang.Localize(j.Name, j.NameEn),
                            QualificationType = j.QualificationType,
                            FavoriteId = j.TeacherFavoriteJobAdvertisements.Select(x => x.Id).FirstOrDefault(),
                            LKAdministrativePositionId = j.LKAdministrativePositionId ?? Guid.Empty,
                            LKAdministrativePositionName = lang.Localize(j.LKAdministrativePosition?.ArabicName, j.LKAdministrativePosition?.EnglishName),
                            LKTeacherLevelId = j.LKTeacherLevelId ?? Guid.Empty,
                            LKTeacherLevelName = lang.Localize(j.LKTeacherLevel?.ArabicName ?? "", j.LKTeacherLevel?.EnglishName ?? ""),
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
                            MaterialName = lang.Localize(j.Material?.Name ?? "", j.Material?.NameEn ?? ""),

                            JobDescription = lang.Localize(j.JobDescription ?? "", j.JobDescriptionEn ?? ""),
                            JobResponsibilities = lang.Localize(j.JobResponsibilities ?? "", j.JobResponsibilitiesEn ?? ""),

                            AdvertisementStartDate = j.AdvertisementStartDate,
                            AdvertisementEndDate = j.AdvertisementEndDate,

                            JobAdvertismentTechnicalSkillsDto = j.JobAdvertismentTechnicalSkills?
                                .Select(t => new GetAllJobAdvertismentTechnicalSkillsByDistanceDto
                                {
                                    TechnicalAppId = t.TechnicalAppId,
                                    TechnicalAppName = t.TechnicalApp?.Name ?? ""
                                }).ToList() ?? new List<GetAllJobAdvertismentTechnicalSkillsByDistanceDto>(),

                            JobAdvertismentPersonalSkillsDto = j.JobAdvertismentPersonalSkills?
                                .Select(p => new GetAllJobAdvertismentPersonalSkillsByDistanceDto
                                {
                                    PersonalSkillId = p.PersonalSkillsId,
                                    PersonalSkillName = lang.Localize(p.PersonalSkills.Name ?? "", p.PersonalSkills.NameEn ?? "")
                                }).ToList() ?? new List<GetAllJobAdvertismentPersonalSkillsByDistanceDto>(),

                            JobAdvertisementCountryDto = j.JobAdvertisementCountries?
                                .Select(c => new GetAllJobAdvertisementCountryByDistanceDto
                                {
                                    LKCountryId = c.LKCountryId,
                                    LKCountryName = lang.Localize(c.LKCountries.ArabicName ?? "", c.LKCountries.EnglishName ?? "")
                                }).ToList() ?? new List<GetAllJobAdvertisementCountryByDistanceDto>(),

                            JobAdvertisementQualificationDto = j.JobAdvertisementQualifications?
                                .Select(q => new GetAllJobAdvertisementQualificationByDistanceDto
                                {
                                    LKQualificationId = q.LKQualificationId,
                                    LKQualificationName = lang.Localize(q.LKQualification.ArabicName ?? "", q.LKQualification.EnglishName ?? "")
                                }).ToList() ?? new List<GetAllJobAdvertisementQualificationByDistanceDto>(),

                            JobAdvertisementSchoolStageDto = j.JobAdvertisementSchoolStage?
                                .Select(s => new GetAllJobAdvertisementSchoolStageByDistanceDto
                                {
                                    LKSchoolStageId = s.LKSchoolStageId,
                                    LKSchoolStageName = lang.Localize(s.LKSchoolStage.ArabicName ?? "", s.LKSchoolStage.EnglishName ?? "")
                                }).ToList() ?? new List<GetAllJobAdvertisementSchoolStageByDistanceDto>(),

                            JobAdvertisementJobBenefitDto = j.JobAdvertisementLKJobBenefit?
                                .Select(b => new GetAllJobAdvertisementJobBenefitByDistanceDto
                                {
                                    LKJobBenefitId = b.LKJobBenefitId,
                                    LKJobBenefitName = lang.Localize(b.LKJobBenefit.ArabicName ?? "", b.LKJobBenefit.EnglishName ?? "")
                                }).ToList() ?? new List<GetAllJobAdvertisementJobBenefitByDistanceDto>(),

                            JobAdvertismentMaterialDto = j.JobAdvertismentMaterials?
                                .Select(m => new GetAllJobAdvertismentMaterialByDistanceDto
                                {
                                    MaterialId = m.MaterialId,
                                    MaterialName = lang.Localize(m.Material.Name ?? "", m.Material.NameEn ?? "")
                                }).ToList() ?? new List<GetAllJobAdvertismentMaterialByDistanceDto>(),

                            JobAdvertisementLanguageDto = j.JobAdvertisementLanguages?
                                .Select(l => new GetAllJobAdvertisementLanguageByDistanceDto
                                {
                                    LKLanguageId = l.LKLanguageId,
                                    LKLanguageName = lang.Localize(l.LKLanguage.ArabicName ?? "", l.LKLanguage.EnglishName ?? ""),
                                    LKLanguageLevelId = l.LKLanguageLevelId,
                                    LKLanguageLevelName = lang.Localize(l.LKLanguageLevel.ArabicName ?? "", l.LKLanguageLevel.EnglishName ?? "")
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
                _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }
}
