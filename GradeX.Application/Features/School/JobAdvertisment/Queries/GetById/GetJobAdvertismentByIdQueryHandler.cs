using GradeX.Application.Features.School.JobAdvertisment.Dto;

namespace GradeX.Application.Features.School.JobAdvertisment.Queries.GetById
{
    public class GetJobAdvertismentByIdQueryHandler(IUnitOfWork _unitOfWork)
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
                                QualificationType = x.QualificationType,
                                MaterialId = x.MaterialId,
                                MaterialNameAr = x.Material.Name,
                                JobDescription = x.JobDescription ?? "",
                                JobResponsibilities = x.JobResponsibilities ?? "",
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
                                TechnicalSkills = x.TechnicalSkills ?? "",
                                PersonalSkills = x.PersonalSkills,
                                LKAdministrativePositionId = x.LKAdministrativePositionId,
                                LKAdministrativePositionNameAr = x.LKAdministrativePosition.ArabicName,
                                LKAdministrativePositionNameEn = x.LKAdministrativePosition.EnglishName,
                                LKTeacherLevelId = x.LKTeacherLevelId,
                                LKTeacherLevelNameAr = x.LKTeacherLevel.ArabicName,
                                LKTeacherLevelNameEn = x.LKTeacherLevel.EnglishName,
                                JobAdvertisementGradeDto = x.JobAdvertisementGrade.Select(g => new JobAdvertisementGradeDto
                                {
                                    Id = g.Id,
                                    GradeId = g.GradeId,
                                    GradeNameAr = g.Grade.NameAr ?? "",
                                    GradeNameEn = g.Grade.NameEn ?? ""
                                }).ToList() ?? null,
                                JobAdvertisementCountryDto = x.JobAdvertisementCountries.Select(c => new JobAdvertisementCountryDto
                                {
                                    Id = c.Id,
                                    LKCountryId = c.LKCountryId,
                                    LKCountryNameAr = c.LKCountries.ArabicName ?? "",
                                    LKCountryNameEn = c.LKCountries.EnglishName ?? "",
                                }).ToList() ?? null,
                                JobAdvertismentMaterialDto = x.JobAdvertismentMaterials.Select(m => new JobAdvertismentMaterialDto
                                {
                                    Id = m.Id,
                                    MaterialId = m.MaterialId,
                                    MaterialNameAr = m.Material.Name ?? ""
                                }).ToList() ?? null,
                                JobAdvertisementJobBenefitDto = x.JobAdvertisementLKJobBenefit.Select(jb => new JobAdvertisementJobBenefitDto
                                {
                                    Id = jb.Id,
                                    LKJobBenefitId = jb.LKJobBenefitId,
                                    LKJobBenefitNameAr = jb.LKJobBenefit.ArabicName ?? "",
                                    LKJobBenefitNameEn = jb.LKJobBenefit.EnglishName ?? ""
                                }).ToList() ?? null,
                                JobAdvertisementLanguageDto = x.JobAdvertisementLanguages.Select(l => new JobAdvertisementLanguageDto
                                {
                                    Id = l.Id,
                                    LKLanguageId = l.LKLanguageId,
                                    LKLanguageNameAr = l.LKLanguage.ArabicName ?? "",
                                    LKLanguageNameEn = l.LKLanguage.EnglishName ?? "",
                                    LKLanguageLevelId = l.LKLanguageLevelId,
                                    LKLanguageLevelNameAr = l.LKLanguageLevel.ArabicName ?? "",
                                    LKLanguageLevelNameEn = l.LKLanguage.EnglishName ?? ""
                                }).ToList() ?? null,
                                JobAdvertisementQualificationDto = x.JobAdvertisementQualifications.Select(q => new JobAdvertisementQualificationDto
                                {
                                    Id = q.Id,
                                    LKQualificationId = q.LKQualificationId,
                                    LKQualificationNameAr = q.LKQualification.ArabicName ?? "",
                                    LKQualificationNameEn = q.LKQualification.EnglishName ?? ""
                                }).ToList() ?? null,
                                JobAdvertisementSchoolStageDto = x.JobAdvertisementSchoolStage.Select(s => new JobAdvertisementSchoolStageDto
                                {
                                    Id = s.Id,
                                    LKSchoolStageId = s.LKSchoolStageId,
                                    LKSchoolStageNameAr = s.LKSchoolStage.ArabicName ?? "",
                                    LKSchoolStageNameEn = s.LKSchoolStage.EnglishName ?? ""
                                }).ToList() ?? null
                            })
                            .FirstOrDefaultAsync(cancellationToken);

                if (entity == null)
                    return ResponseResult<JobAdvertismentDto>.Error("NOT_FOUND");


                return ResponseResult<JobAdvertismentDto>.Success(entity, "RETRIEVED_SUCCESSFULLY");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
