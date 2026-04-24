
using GradeX.Application.Features.School.JobAdvertisment.Dto;

namespace GradeX.Application.Features.School.JobAdvertisment.Queries.GetAll
{
    public class GetAllJobAdvertismentBySchoolIdQueryHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetAllJobAdvertismentBySchoolIdQuery ,ResponseResult<GetAllJobAdvertismentDto>>
    {
        public async Task<ResponseResult<GetAllJobAdvertismentDto>> Handle(GetAllJobAdvertismentBySchoolIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var pagination = new PaginationResultDto();

                var entityModel = _unitOfWork.Repository<Domain.Entities.School.JobAdvertisement>()
                .GetAllAsNoTracking(
                    where: j =>
                        j.SchoolBranchesId == request.SchoolBranchId &&
                        (string.IsNullOrEmpty(request.SearchName) || j.Name.Contains(request.SearchName)) &&
                        (!request.MaterialId.HasValue || j.MaterialId == request.MaterialId.Value) &&

                        (!request.LKCountryId.HasValue ||
                            j.Nationality == Nationality.All ||  
                            j.JobAdvertisementCountries.Any(c => c.LKCountryId == request.LKCountryId)) &&

                        (!request.LKSchoolStageId.HasValue || j.JobAdvertisementSchoolStage.Any(c => c.LKSchoolStageId == request.LKSchoolStageId)) &&
                        (!request.WorkShedule.HasValue || j.WorkShedule == request.WorkShedule.Value) &&

                        (!request.IsActive.HasValue ||
                        (request.IsActive.Value == true &&
                            j.AdvertisementStartDate <= DateTime.UtcNow &&
                            j.AdvertisementEndDate >= DateTime.UtcNow) ||
                        (request.IsActive.Value == false &&
                            (j.AdvertisementStartDate > DateTime.UtcNow ||
                              j.AdvertisementEndDate < DateTime.UtcNow))),

                    pageIndex: request.PageIndex,
                    pageSize: request.PageSize,
                    ref pagination)
                .Include(j => j.SchoolBranches)
                    .ThenInclude(sb => sb.School)
                .Include(j => j.Material)
                .Include(j => j.JobAdvertismentTechnicalSkills)
                    .ThenInclude(ts => ts.TechnicalApp)
                .Include(j => j.JobAdvertismentPersonalSkills)
                    .ThenInclude(ps => ps.PersonalSkills)
                .Include(j => j.LKAdministrativePosition)
                .Include(j => j.LKTeacherLevel)
                .Include(j => j.JobAdvertisementCountries)
                    .ThenInclude(c => c.LKCountries)
                .Include(j => j.JobAdvertismentMaterials)
                    .ThenInclude(m => m.Material)
                .Include(j => j.JobAdvertisementLKJobBenefit)
                    .ThenInclude(jb => jb.LKJobBenefit)
                .Include(j => j.JobAdvertisementLanguages)
                    .ThenInclude(l => l.LKLanguage)
                .Include(j => j.JobAdvertisementLanguages)
                    .ThenInclude(l => l.LKLanguageLevel)
                .Include(j => j.JobAdvertisementQualifications)
                    .ThenInclude(q => q.LKQualification)
                .Include(j => j.JobAdvertisementSchoolStage)
                    .ThenInclude(s => s.LKSchoolStage)
                .ToList();

                var entity =  entityModel.Select(x => new JobAdvertismentDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    NameEn = x.NameEn,
                    SchoolBranchId = x.SchoolBranchesId,
                    SchoolNameAr = x.SchoolBranches.School.NameAr,
                    SchoolNameEn = x.SchoolBranches.School.NameEn,
                    ApplicantsCount = 0,
                    QualificationType = x.QualificationType,
                    MaterialId = x.MaterialId,
                    MaterialNameAr = x.Material.Name,
                    JobDescription = x.JobDescription ?? "",
                    JobDescriptionEn = x.JobDescriptionEn ?? "",
                    JobResponsibilities = x.JobResponsibilities ?? "",
                    JobResponsibilitiesEn = x.JobResponsibilitiesEn ?? "",
                    NoticePeriod = x.NoticePeriod,
                    NoticePeriodDate = x.NoticePeriodDate ?? null,
                    AdvertisementStartDate = x.AdvertisementStartDate,
                    AdvertisementEndDate = x.AdvertisementEndDate,
                    Nationality = x.Nationality,
                    Salary = x.Salary,
                    MinimumSalary = x.MinimumSalary ?? 0,
                    MaximumSalary = x.MaximumSalary ?? 0,
                    TeacherGender = x.TeacherGender,
                    YearsExperience = x.YearsExperience,
                    WorkShedule = x.WorkShedule,
                    WorkStartTime = x.WorkStartTime,
                    WorkEndTime = x.WorkEndTime,
                    JobAdvertismentTechnicalSkillsDto = x.JobAdvertismentTechnicalSkills?.Select(ts => new JobAdvertismentTechnicalSkillsDto
                    {
                        Id = ts.Id,
                        TechnicalAppId = ts.TechnicalAppId,
                        TechnicalAppName = ts.TechnicalApp?.Name,
                    }).ToList() ?? new List<JobAdvertismentTechnicalSkillsDto>(),
                    JobAdvertismentPersonalSkillsDto = x.JobAdvertismentPersonalSkills?.Select(ps => new JobAdvertismentPersonalSkillsDto
                    {
                        Id = ps.Id,
                        PersonalSkillId = ps.PersonalSkillsId,
                        PersonalSkillName = ps.PersonalSkills?.Name
                    }).ToList() ?? new List<JobAdvertismentPersonalSkillsDto>(),
                    LKAdministrativePositionId = x.LKAdministrativePositionId ?? Guid.Empty,
                    LKAdministrativePositionNameAr = x.LKAdministrativePosition?.ArabicName ?? "",
                    LKAdministrativePositionNameEn = x.LKAdministrativePosition?.EnglishName ?? "",
                    LKTeacherLevelId = x.LKTeacherLevelId ?? Guid.Empty,
                    LKTeacherLevelNameAr = x.LKTeacherLevel?.ArabicName ?? "",
                    LKTeacherLevelNameEn = x.LKTeacherLevel?.EnglishName ?? "",
                    JobAdvertisementCountryDto = x.JobAdvertisementCountries?.Select(c => new JobAdvertisementCountryDto
                    {
                        Id = c.Id,
                        LKCountryId = c.LKCountryId,
                        LKCountryNameAr = c.LKCountries?.ArabicName ?? "",
                        LKCountryNameEn = c.LKCountries?.EnglishName ?? "",
                    }).ToList() ?? new List<JobAdvertisementCountryDto>(),
                    JobAdvertismentMaterialDto = x.JobAdvertismentMaterials?.Select(m => new JobAdvertismentMaterialDto
                    {
                        Id = m.Id,
                        MaterialId = m.MaterialId,
                        MaterialNameAr = m.Material?.Name ?? ""
                    }).ToList() ?? new List<JobAdvertismentMaterialDto>(),
                    JobAdvertisementJobBenefitDto = x.JobAdvertisementLKJobBenefit.Select(jb => new JobAdvertisementJobBenefitDto
                    {
                        Id = jb.Id,
                        LKJobBenefitId = jb.LKJobBenefitId,
                        LKJobBenefitNameAr = jb.LKJobBenefit?.ArabicName ?? "",
                        LKJobBenefitNameEn = jb.LKJobBenefit?.EnglishName ?? ""
                    }).ToList() ?? new List<JobAdvertisementJobBenefitDto>(),
                    JobAdvertisementLanguageDto = x.JobAdvertisementLanguages?.Select(l => new JobAdvertisementLanguageDto
                    {
                        Id = l.Id,
                        LKLanguageId = l.LKLanguageId,
                        LKLanguageNameAr = l.LKLanguage?.ArabicName ?? "",
                        LKLanguageNameEn = l.LKLanguage?.EnglishName ?? "",
                        LKLanguageLevelId = l.LKLanguageLevelId,
                        LKLanguageLevelNameAr = l.LKLanguageLevel?.ArabicName ?? "",
                        LKLanguageLevelNameEn = l.LKLanguage?.EnglishName ?? ""
                    }).ToList() ?? new List<JobAdvertisementLanguageDto>(),
                    JobAdvertisementQualificationDto = x.JobAdvertisementQualifications?.Select(q => new JobAdvertisementQualificationDto
                    {
                        Id = q.Id,
                        LKQualificationId = q.LKQualificationId,
                        LKQualificationNameAr = q.LKQualification?.ArabicName ?? "",
                        LKQualificationNameEn = q.LKQualification?.EnglishName ?? ""
                    }).ToList() ?? new List<JobAdvertisementQualificationDto>(),
                    JobAdvertisementSchoolStageDto = x.JobAdvertisementSchoolStage?.Select(s => new JobAdvertisementSchoolStageDto
                    {
                        Id = s.Id,
                        LKSchoolStageId = s.LKSchoolStageId,
                        LKSchoolStageNameAr = s.LKSchoolStage?.ArabicName ?? "",
                        LKSchoolStageNameEn = s.LKSchoolStage?.EnglishName ?? ""
                    }).ToList() ?? new List<JobAdvertisementSchoolStageDto>()
                }).ToList();

                var jobIds = entity.Select(x => x.Id).ToList();

                var applicantsCount = _unitOfWork.Repository<Domain.Entities.School.ApplicationsJobAdvertisement>()
                    .GetAllAsNoTracking(x => jobIds.Contains(x.JobAdvertisementId))
                    .GroupBy(x => x.JobAdvertisementId)
                    .Select(g => new { JobId = g.Key, Count = g.Count() })
                    .ToDictionary(x => x.JobId, x => x.Count);

                foreach (var job in entity)
                {
                    job.ApplicantsCount =
                        applicantsCount.TryGetValue(job.Id, out var count)
                            ? count
                            : 0;
                }

                if (entity == null)
                    return ResponseResult<GetAllJobAdvertismentDto>.Error(_localizer["NOT_FOUND"]);

                var response = new GetAllJobAdvertismentDto
                {
                    JobAdvertismentDto = entity,
                    TotalItems = pagination.TotalItems,
                    TotalPages = pagination.TotalPages,
                    PageIndex = pagination.PageIndex,
                    PageSize = pagination.PageSize
                };

                return ResponseResult<GetAllJobAdvertismentDto>.Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
