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
            try
            {
                var lang = request.Language?.ToLower() ?? "ar";

                #region User Location
                double userLat;
                double userLng;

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

                    if (user?.Latitude.HasValue != true || user?.Longitude.HasValue != true)
                        throw new NotFoundException("UserLocationNotFound");

                    userLat = user.Latitude.Value;
                    userLng = user.Longitude.Value;
                }
                #endregion

                #region Distance Setting & Approx Bounding Box
                var distanceKm = _unitOfWork
                    .Repository<Domain.Entities.SystemSetting>()
                    .GetAllAsNoTracking(x => true)
                    .Select(x => x.SchoolDistance)
                    .FirstOrDefault();

                // Approx bounding box in degrees
                double latDiff = distanceKm / 111.0;
                double lngDiff = distanceKm / (111.0 * Math.Cos(userLat * Math.PI / 180));

                //latDiff = Math.Min(latDiff, 90);
                //lngDiff = Math.Min(lngDiff, 180);

                latDiff = Math.Round(latDiff, 6);
                lngDiff = Math.Round(lngDiff, 6);


                #endregion

                #region Filter Branches with Bounding Box + Pagination
                var minLat = Math.Max(-90, userLat - latDiff);
                var maxLat = Math.Min(90, userLat + latDiff);

                var minLng = Math.Max(-180, userLng - lngDiff);
                var maxLng = Math.Min(180, userLng + lngDiff);

                var branchesQuery = _unitOfWork
                    .Repository<SchoolBranches>()
                    .GetAllAsNoTracking(b =>
                        b.Latitude >= minLat &&
                        b.Latitude <= maxLat &&
                        b.Longitude >= minLng &&
                        b.Longitude <= maxLng
                    );


                // Optional filters
                //if (request.AcademicSystemId.HasValue)
                //    branchesQuery = branchesQuery.Where(b => b.School.AcademicSystemId == request.AcademicSystemId);
                //if (request.SchoolGender.HasValue)
                //    branchesQuery = branchesQuery.Where(b => b.School.SchoolGender == request.SchoolGender);
                //if (request.LKSchoolStageIds != null && request.LKSchoolStageIds.Any())
                //    branchesQuery = branchesQuery.Where(b =>
                //        b.School.SchoolStages.Any(ss => request.LKSchoolStageIds.Contains(ss.LKSchoolStageId)));

                // Pagination on branches first
                var totalBranches = await branchesQuery.CountAsync(cancellationToken);
                var totalPages = (int)Math.Ceiling(totalBranches / (double)request.PageSize);

                var pagedBranches = await branchesQuery
                    .OrderBy(b => b.Id) // simple ordering for pagination
                    .Skip((request.PageIndex - 1) * request.PageSize)
                    .Take(request.PageSize)
                    .ToListAsync(cancellationToken);
                #endregion

                #region Calculate Distance & Order
                var branchesWithDistance = pagedBranches
    .Select(b => new
    {
        Branch = b,
        DistanceKm = DistanceHelpers.CalculateDistance(
            userLat,
            userLng,
            b.Latitude!.Value,
            b.Longitude!.Value)
    })
    .Select(b => new GetAllJobAdvertismentByDistanceDto
    {
        SchoolBranchId = b.Branch.Id,
        SchoolName = lang == "en" ? b.Branch.School.NameEn : b.Branch.School.NameAr,
        Latitude = b.Branch.Latitude,
        Longitude = b.Branch.Longitude,
        DistanceKm = b.DistanceKm,
        JobAdvertisments = b.Branch.JobAdvertisement.Select(j => new GetAllJobAdvertismentByBranchDto
        {
            Id = j.Id,
            Name = lang == "en" ? j.NameEn : j.Name,
            QualificationType = j.QualificationType,
            LKAdministrativePositionId = j.LKAdministrativePositionId ?? Guid.Empty,
            LKAdministrativePositionName = lang == "en"
                ? j.LKAdministrativePosition.EnglishName
                : j.LKAdministrativePosition.ArabicName,
            LKTeacherLevelId = j.LKTeacherLevelId ?? Guid.Empty,
            LKTeacherLevelName = lang == "en"
                ? j.LKTeacherLevel.EnglishName
                : j.LKTeacherLevel.ArabicName,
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
            MaterialName = lang == "en" ? j.Material.NameEn : j.Material.Name,
            JobDescription = lang == "en" ? j.JobDescriptionEn : j.JobDescription,
            JobResponsibilities = lang == "en" ? j.JobResponsibilitiesEn : j.JobResponsibilities,
            AdvertisementStartDate = j.AdvertisementStartDate,
            AdvertisementEndDate = j.AdvertisementEndDate,
            JobAdvertismentTechnicalSkillsDto = j.JobAdvertismentTechnicalSkills.Select(t => new GetAllJobAdvertismentTechnicalSkillsByDistanceDto
            {
                Id = t.Id,
                TechnicalAppId = t.TechnicalAppId,
                TechnicalAppName = t.TechnicalApp.Name ?? ""
            }).ToList(),
            JobAdvertismentPersonalSkillsDto = j.JobAdvertismentPersonalSkills.Select(p => new GetAllJobAdvertismentPersonalSkillsByDistanceDto
            {
                Id = p.Id,
                PersonalSkillId = p.PersonalSkillsId,
                PersonalSkillName = lang == "en" ? p.PersonalSkills.NameEn : p.PersonalSkills.Name
            }).ToList(),
            JobAdvertisementCountryDto = j.JobAdvertisementCountries.Select(c => new GetAllJobAdvertisementCountryByDistanceDto
            {
                Id = c.Id,
                LKCountryId = c.LKCountryId,
                LKCountryName = lang == "en" ? c.LKCountries.EnglishName : c.LKCountries.ArabicName
            }).ToList(),
            JobAdvertisementQualificationDto = j.JobAdvertisementQualifications.Select(q => new GetAllJobAdvertisementQualificationByDistanceDto
            {
                Id = q.Id,
                LKQualificationId = q.LKQualificationId,
                LKQualificationName = lang == "en" ? q.LKQualification.EnglishName : q.LKQualification.ArabicName
            }).ToList(),
            JobAdvertisementSchoolStageDto = j.JobAdvertisementSchoolStage.Select(s => new GetAllJobAdvertisementSchoolStageByDistanceDto
            {
                Id = s.Id,
                LKSchoolStageId = s.LKSchoolStageId,
                LKSchoolStageName = lang == "en" ? s.LKSchoolStage.EnglishName : s.LKSchoolStage.ArabicName
            }).ToList(),
            JobAdvertisementJobBenefitDto = j.JobAdvertisementLKJobBenefit.Select(b => new GetAllJobAdvertisementJobBenefitByDistanceDto
            {
                Id = b.Id,
                LKJobBenefitId = b.LKJobBenefitId,
                LKJobBenefitName = lang == "en" ? b.LKJobBenefit.EnglishName : b.LKJobBenefit.ArabicName
            }).ToList(),
            JobAdvertismentMaterialDto = j.JobAdvertismentMaterials.Select(m => new GetAllJobAdvertismentMaterialByDistanceDto
            {
                Id = m.Id,
                MaterialId = m.MaterialId,
                MaterialName = lang == "en" ? m.Material.NameEn : m.Material.Name
            }).ToList(),
            JobAdvertisementLanguageDto = j.JobAdvertisementLanguages.Select(l => new GetAllJobAdvertisementLanguageByDistanceDto
            {
                Id = l.Id,
                LKLanguageId = l.LKLanguageId,
                LKLanguageName = lang == "en" ? l.LKLanguage.EnglishName ?? "" : l.LKLanguage.ArabicName ?? "",
                LKLanguageLevelId = l.LKLanguageLevelId,
                LKLanguageLevelName = lang == "en" ? l.LKLanguageLevel.EnglishName : l.LKLanguageLevel.ArabicName
            }).ToList()
        }).ToList()
    }).ToList();


                branchesWithDistance = request.IsNearset
                    ? branchesWithDistance.OrderBy(x => x.DistanceKm).ToList()
                    : branchesWithDistance.OrderByDescending(x => x.DistanceKm).ToList();
                #endregion

                #region Flatten Job Ads & Pagination
                var allJobAds = branchesWithDistance
                 .SelectMany(b => b.JobAdvertisments.Select(j => new
                 {
                     BranchDto = b,
                     JobDto = j
                 }))
                 .ToList();


                var totalItems = allJobAds.Count;
                var pagedJobAds = allJobAds
                  .Skip((request.PageIndex - 1) * request.PageSize)
                  .Take(request.PageSize)
                  .ToList();

                var items = pagedJobAds
                    .GroupBy(x => x.BranchDto.SchoolBranchId)
                    .Select(g =>
                    {
                        var branch = g.First().BranchDto;
                        branch.JobAdvertisments = g.Select(x => x.JobDto).ToList();
                        return branch;
                    })
                    .ToList();

                #endregion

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
            catch (Exception)
            {
                throw;
            }
        }
    }
}