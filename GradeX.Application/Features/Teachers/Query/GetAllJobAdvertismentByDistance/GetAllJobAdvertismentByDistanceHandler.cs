using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Helpers;
using Microsoft.AspNetCore.Identity;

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

            #region Branches + Distance (IN MEMORY)
            var branches = await _unitOfWork.Repository<SchoolBranches>()
                .GetAllAsNoTracking(b =>
                    !b.IsDeleted &&
                    b.Latitude.HasValue &&
                    b.Longitude.HasValue &&
                    b.School.SchoolStatus == SchoolStatus.Accept)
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

            var branchesWithDistance = branches
                .Select(b => new
                {
                    Branch = b,
                    DistanceKm = DistanceHelpers.CalculateDistance(
                        userLat,
                        userLng,
                        b.Latitude!.Value,
                        b.Longitude!.Value)
                })
                .ToDictionary(x => x.Branch.Id);
            #endregion

            var branchIds = branchesWithDistance.Keys.ToList();

            #region JobAds FROM DB (PURE SQL)
            var jobAdsQuery = _unitOfWork.Repository<JobAdvertisement>()
                .GetAllAsNoTracking(j =>
                    branchIds.Contains(j.SchoolBranchesId) &&
                    j.AdvertisementEndDate >= DateTime.UtcNow);

            var totalItems = await jobAdsQuery.CountAsync(cancellationToken);

            var jobAdsFromDb = await jobAdsQuery
                .ToListAsync(cancellationToken); // 👈 IMPORTANT
            #endregion

            #region Attach Distance (IN MEMORY)
            var jobAdsWithDistance = jobAdsFromDb
                .Select(j => new
                {
                    Job = j,
                    Branch = branchesWithDistance[j.SchoolBranchesId]
                });
            #endregion

            #region Order + Pagination
            var orderedJobAds = request.IsNearset
                ? jobAdsWithDistance.OrderBy(j => j.Branch.DistanceKm)
                : jobAdsWithDistance.OrderByDescending(j => j.Branch.DistanceKm);

            var pagedJobAds = orderedJobAds
                .Skip((request.PageIndex - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();
            #endregion

            #region Group By School
            var items = pagedJobAds
                .GroupBy(j => j.Job.SchoolBranchesId)
                .Select(g =>
                {
                    var branch = branchesWithDistance[g.Key];

                    return new GetAllJobAdvertismentByDistanceDto
                    {
                        SchoolBranchId = g.Key,
                        SchoolName = branch.Branch.SchoolName ?? "",
                        City = branch.Branch.City,
                        CodeSchoolCity = branch.Branch.CodeSchoolCity,
                        Neighborhood = branch.Branch.Neighborhood,
                        Region = branch.Branch.Region,
                        Street = branch.Branch.Street,
                        Address = branch.Branch.Address ?? "",
                        Latitude = branch.Branch.Latitude,
                        Longitude = branch.Branch.Longitude,
                        DistanceKm = branch.DistanceKm,
                        JobAdvertisments = g.Select(j => new GetAllJobAdvertismentByBranchDto
                        {

                            Id = j.Job.Id,
                            Name = lang == "en" ? j.Job.NameEn : j.Job.Name ?? "",
                            QualificationType = j.Job.QualificationType,
                            LKAdministrativePositionId = j.Job.LKAdministrativePositionId ?? Guid.Empty,
                            LKAdministrativePositionName = lang == "en"
                                        ? j.Job.LKAdministrativePosition?.EnglishName ?? ""
                                        : j.Job.LKAdministrativePosition?.ArabicName ?? "",
                            LKTeacherLevelId = j.Job.LKTeacherLevelId ?? Guid.Empty,
                            LKTeacherLevelName = lang == "en"
                                        ? j.Job.LKTeacherLevel?.EnglishName ?? ""
                                        : j.Job.LKTeacherLevel?.ArabicName ?? "",
                            Salary = j.Job.Salary,
                            MinimumSalary = j.Job.MinimumSalary ?? 0,
                            MaximumSalary = j.Job.MaximumSalary ?? 0,
                            WorkShedule = j.Job.WorkShedule,
                            WorkStartTime = j.Job.WorkStartTime,
                            WorkEndTime = j.Job.WorkEndTime,
                            TeacherGender = j.Job.TeacherGender,
                            YearsExperience = j.Job.YearsExperience,
                            NoticePeriod = j.Job.NoticePeriod,
                            NoticePeriodDate = j.Job.NoticePeriodDate ?? null,
                            Nationality = j.Job.Nationality,
                            MaterialId = j.Job.MaterialId,
                            MaterialName = lang == "en" ? j.Job.Material?.NameEn ?? "" : j.Job.Material?.Name ?? "",
                            JobDescription = lang == "en" ? j.Job.JobDescriptionEn : j.Job.JobDescription,
                            JobResponsibilities = lang == "en" ? j.Job.JobResponsibilitiesEn : j.Job.JobResponsibilities,
                            AdvertisementStartDate = j.Job.AdvertisementStartDate,
                            AdvertisementEndDate = j.Job.AdvertisementEndDate,
                            JobAdvertismentTechnicalSkillsDto = j.Job.JobAdvertismentTechnicalSkills?
                                        .Select(t => new GetAllJobAdvertismentTechnicalSkillsByDistanceDto
                                        {
                                            Id = t.Id,
                                            TechnicalAppId = t.TechnicalAppId,
                                            TechnicalAppName = t.TechnicalApp?.Name ?? ""
                                        }).ToList() ?? new List<GetAllJobAdvertismentTechnicalSkillsByDistanceDto>(),

                            JobAdvertismentPersonalSkillsDto = j.Job.JobAdvertismentPersonalSkills
                                            .Select(p => new GetAllJobAdvertismentPersonalSkillsByDistanceDto
                                            {
                                                Id = p.Id,
                                                PersonalSkillId = p.PersonalSkillsId,
                                                PersonalSkillName = lang == "en" ? p.PersonalSkills.NameEn : p.PersonalSkills.Name
                                            }).ToList() ?? new List<GetAllJobAdvertismentPersonalSkillsByDistanceDto>(),
                            JobAdvertisementCountryDto = j.Job.JobAdvertisementCountries
                                        !.Select(c => new GetAllJobAdvertisementCountryByDistanceDto
                                        {
                                            Id = c.Id,
                                            LKCountryId = c.LKCountryId,
                                            LKCountryName = lang == "en" ? c.LKCountries.EnglishName : c.LKCountries.ArabicName
                                        }).ToList() ?? new List<GetAllJobAdvertisementCountryByDistanceDto>(),
                            JobAdvertisementQualificationDto = j.Job.JobAdvertisementQualifications
                                        .Select(q => new GetAllJobAdvertisementQualificationByDistanceDto
                                        {
                                            Id = q.Id,
                                            LKQualificationId = q.LKQualificationId,
                                            LKQualificationName = lang == "en" ? q.LKQualification.EnglishName : q.LKQualification.ArabicName
                                        }).ToList() ?? new List<GetAllJobAdvertisementQualificationByDistanceDto>(),
                            JobAdvertisementSchoolStageDto = j.Job.JobAdvertisementSchoolStage
                                        .Select(s => new GetAllJobAdvertisementSchoolStageByDistanceDto
                                        {
                                            Id = s.Id,
                                            LKSchoolStageId = s.LKSchoolStageId,
                                            LKSchoolStageName = lang == "en" ? s.LKSchoolStage.EnglishName : s.LKSchoolStage.ArabicName
                                        }).ToList() ?? new List<GetAllJobAdvertisementSchoolStageByDistanceDto>(),
                            JobAdvertisementJobBenefitDto = j.Job.JobAdvertisementLKJobBenefit
                                        .Select(b => new GetAllJobAdvertisementJobBenefitByDistanceDto
                                        {
                                            Id = b.Id,
                                            LKJobBenefitId = b.LKJobBenefitId,
                                            LKJobBenefitName = lang == "en" ? b.LKJobBenefit.EnglishName : b.LKJobBenefit.ArabicName
                                        }).ToList(),
                            JobAdvertismentMaterialDto = j.Job.JobAdvertismentMaterials
                                        .Select(m => new GetAllJobAdvertismentMaterialByDistanceDto
                                        {
                                            Id = m.Id,
                                            MaterialId = m.MaterialId,
                                            MaterialName = lang == "en" ? m.Material.NameEn : m.Material.Name
                                        }).ToList() ?? new List<GetAllJobAdvertismentMaterialByDistanceDto>(),
                            JobAdvertisementLanguageDto = j.Job.JobAdvertisementLanguages
                                        .Select(l => new GetAllJobAdvertisementLanguageByDistanceDto
                                        {
                                            Id = l.Id,
                                            LKLanguageId = l.LKLanguageId,
                                            LKLanguageName = lang == "en" ? l.LKLanguage.EnglishName : l.LKLanguage.ArabicName,
                                            LKLanguageLevelId = l.LKLanguageLevelId,
                                            LKLanguageLevelName = lang == "en" ? l.LKLanguageLevel.EnglishName : l.LKLanguageLevel.ArabicName
                                        }).ToList() ?? new List<GetAllJobAdvertisementLanguageByDistanceDto>()


                        }).ToList()
                    };
                }).ToList();
            #endregion
            var totalPages = (int)Math.Ceiling(totalItems / (double)request.PageSize);

            return TeacherResponseResult<GetAllJobAdvertismentByDistanceResponse>.Success(
                new GetAllJobAdvertismentByDistanceResponse
                {
                    Schools = items,
                    TotalItems = totalItems,
                    TotalPages = totalPages,
                    PageIndex = request.PageIndex,
                    PageSize = request.PageSize
                },
                "RETRIEVED_SUCCESSFULLY");
        }
    }
}