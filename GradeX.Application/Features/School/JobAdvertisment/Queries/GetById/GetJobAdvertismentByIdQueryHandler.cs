using GradeX.Application.Features.School.JobAdvertisment.Dto;

namespace GradeX.Application.Features.School.JobAdvertisment.Queries.GetById
{
    public class GetJobAdvertismentByIdQueryHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetJobAdvertismentByIdQuery, ResponseResult<JobAdvertismentDto>>
    {
        public async Task<ResponseResult<JobAdvertismentDto>> Handle(GetJobAdvertismentByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = await _unitOfWork.Repository<Domain.Entities.School.JobAdvertisement>()
                            .GetAllAsTracking(x => x.Id == request.Id)
                            .Select(x => new JobAdvertismentDto
                            {
                                Id = x.Id,
                                Name = x.Name,
                                NameEn = x.NameEn,
                                SchoolBranchId = x.SchoolBranchesId,
                                SchoolNameAr = x.SchoolBranches.School.NameAr,
                                SchoolNameEn = x.SchoolBranches.School.NameEn,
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
                            .FirstOrDefaultAsync(cancellationToken);

                if (entity == null)
                    return ResponseResult<JobAdvertismentDto>.Error(_localizer["NOT_FOUND"]);


                return ResponseResult<JobAdvertismentDto>.Success(entity, _localizer["RETRIEVED_SUCCESSFULLY"]);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
