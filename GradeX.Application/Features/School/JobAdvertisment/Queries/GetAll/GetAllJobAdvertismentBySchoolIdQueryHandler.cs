
using GradeX.Application.Features.School.JobAdvertisment.Dto;

namespace GradeX.Application.Features.School.JobAdvertisment.Queries.GetAll
{
    public class GetAllJobAdvertismentBySchoolIdQueryHandler(IUnitOfWork _unitOfWork)
        : IRequestHandler<GetAllJobAdvertismentBySchoolIdQuery ,ResponseResult<GetAllJobAdvertismentDto>>
    {
        public async Task<ResponseResult<GetAllJobAdvertismentDto>> Handle(GetAllJobAdvertismentBySchoolIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var pagination = new PaginationResultDto();

                var entity = _unitOfWork.Repository<Domain.Entities.School.JobAdvertisement>()
                            .GetAll(
                           where : j => 
                           j.SchoolBranchesId == request.SchoolBranchId &&
                            (string.IsNullOrEmpty(request.SearchName) || j.Name.Contains(request.SearchName)) &&
                            (!request.MaterialId.HasValue || j.MaterialId == request.MaterialId.Value) &&
                            (!request.LKCountryId.HasValue || j.JobAdvertisementCountries.Any(c => c.LKCountryId == request.LKCountryId)) &&
                            (!request.LKSchoolStageId.HasValue || j.JobAdvertisementSchoolStage.Any(c => c.LKSchoolStageId == request.LKSchoolStageId)) &&
                            (!request.WorkShedule.HasValue || j.WorkShedule == request.WorkShedule.Value),
                            pageNumber: request.PageIndex, pageSize: request.PageSize, ref pagination,
                            orderBy: g => g.Created,
                            descending: true)
                            .Select(x => new JobAdvertismentDto
                            {
                                Id = x.Id,
                                Name = x.Name,
                                NameEn = x.NameEn,
                                SchoolBranchId = x.SchoolBranchesId,
                                SchoolNameAr = x.SchoolBranches.School.NameAr,
                                SchoolNameEn = x.SchoolBranches.School.NameEn,
                                ApplicantsCount = x.ApplicationsJobAdvertisements.Count(),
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
                                JobAdvertismentTechnicalSkillsDto = x.JobAdvertismentTechnicalSkills.Select(ts => new JobAdvertismentTechnicalSkillsDto
                                {
                                    Id = ts.Id,
                                    TechnicalAppId = ts.TechnicalAppId,
                                    TechnicalAppName = ts.TechnicalApp.Name,
                                }).ToList() ?? new List<JobAdvertismentTechnicalSkillsDto>(),
                                JobAdvertismentPersonalSkillsDto = x.JobAdvertismentPersonalSkills.Select(ps => new JobAdvertismentPersonalSkillsDto
                                {
                                    Id = ps.Id,
                                    PersonalSkillId = ps.PersonalSkillsId,
                                    PersonalSkillName = ps.PersonalSkills.Name
                                }).ToList() ?? new List<JobAdvertismentPersonalSkillsDto>(),
                                LKAdministrativePositionId = x.LKAdministrativePositionId ?? Guid.Empty,
                                LKAdministrativePositionNameAr = x.LKAdministrativePosition.ArabicName ?? "",
                                LKAdministrativePositionNameEn = x.LKAdministrativePosition.EnglishName ?? "",
                                LKTeacherLevelId = x.LKTeacherLevelId ?? Guid.Empty,
                                LKTeacherLevelNameAr = x.LKTeacherLevel.ArabicName ?? "",
                                LKTeacherLevelNameEn = x.LKTeacherLevel.EnglishName ?? "",
                                JobAdvertisementCountryDto = x.JobAdvertisementCountries.Select(c => new JobAdvertisementCountryDto
                                {
                                    Id = c.Id,
                                    LKCountryId = c.LKCountryId,
                                    LKCountryNameAr = c.LKCountries.ArabicName ?? "",
                                    LKCountryNameEn = c.LKCountries.EnglishName ?? "",
                                }).ToList() ?? new List<JobAdvertisementCountryDto>(),
                                JobAdvertismentMaterialDto = x.JobAdvertismentMaterials.Select(m => new JobAdvertismentMaterialDto
                                {
                                    Id = m.Id,
                                    MaterialId = m.MaterialId,
                                    MaterialNameAr = m.Material.Name ?? ""
                                }).ToList() ?? new List<JobAdvertismentMaterialDto>(),
                                JobAdvertisementJobBenefitDto = x.JobAdvertisementLKJobBenefit.Select(jb => new JobAdvertisementJobBenefitDto
                                {
                                    Id = jb.Id,
                                    LKJobBenefitId = jb.LKJobBenefitId,
                                    LKJobBenefitNameAr = jb.LKJobBenefit.ArabicName ?? "",
                                    LKJobBenefitNameEn = jb.LKJobBenefit.EnglishName ?? ""
                                }).ToList() ?? new List<JobAdvertisementJobBenefitDto>(),
                                JobAdvertisementLanguageDto = x.JobAdvertisementLanguages.Select(l => new JobAdvertisementLanguageDto
                                {
                                    Id = l.Id,
                                    LKLanguageId = l.LKLanguageId,
                                    LKLanguageNameAr = l.LKLanguage.ArabicName ?? "",
                                    LKLanguageNameEn = l.LKLanguage.EnglishName ?? "",
                                    LKLanguageLevelId = l.LKLanguageLevelId,
                                    LKLanguageLevelNameAr = l.LKLanguageLevel.ArabicName ?? "",
                                    LKLanguageLevelNameEn = l.LKLanguage.EnglishName ?? ""
                                }).ToList() ?? new List<JobAdvertisementLanguageDto>(),
                                JobAdvertisementQualificationDto = x.JobAdvertisementQualifications.Select(q => new JobAdvertisementQualificationDto
                                {
                                    Id = q.Id,
                                    LKQualificationId = q.LKQualificationId,
                                    LKQualificationNameAr = q.LKQualification.ArabicName ?? "",
                                    LKQualificationNameEn = q.LKQualification.EnglishName ?? ""
                                }).ToList() ?? new List<JobAdvertisementQualificationDto>(),
                                JobAdvertisementSchoolStageDto = x.JobAdvertisementSchoolStage.Select(s => new JobAdvertisementSchoolStageDto
                                {
                                    Id = s.Id,
                                    LKSchoolStageId = s.LKSchoolStageId,
                                    LKSchoolStageNameAr = s.LKSchoolStage.ArabicName ?? "",
                                    LKSchoolStageNameEn = s.LKSchoolStage.EnglishName ?? ""
                                }).ToList() ?? new List<JobAdvertisementSchoolStageDto>()
                            })
                            .ToList();

                if (entity == null)
                    return ResponseResult<GetAllJobAdvertismentDto>.Error("NOT_FOUND");

                var response = new GetAllJobAdvertismentDto
                {
                    JobAdvertismentDto = entity,
                    TotalItems = pagination.TotalItems,
                    TotalPages = pagination.TotalPages,
                    PageIndex = pagination.PageIndex,
                    PageSize = pagination.PageSize
                };

                return ResponseResult<GetAllJobAdvertismentDto>.Success(response, "RETRIEVED_SUCCESSFULLY");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
