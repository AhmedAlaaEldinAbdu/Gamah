using GradeX.Application.Features.School.JobAdvertisment.Dto;
using GradeX.Application.Features.School.JobAdvertisment.Queries.GetById;

namespace GradeX.Application.Features.School.JobAdvertisment.Command.Create
{
    public class CreateJobAdvertismentCommandHandler(
        IUnitOfWork _unitOfWork,
        IMediator _mediator, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<CreateJobAdvertismentCommand, ResponseResult<JobAdvertismentDto>>
    {
        public async Task<ResponseResult<JobAdvertismentDto>> Handle(
            CreateJobAdvertismentCommand request,
            CancellationToken cancellationToken)
        {
            try
            {
                var dto = request.CreateJobAdvertismentDto;

                var job = new Domain.Entities.School.JobAdvertisement
                {
                    Name = dto.Name,
                    NameEn = dto.NameEn,
                    SchoolBranchesId = dto.SchoolBranchId,
                    QualificationType = dto.QualificationType,
                    MaterialId = dto.MaterialId,
                    JobDescription = dto.JobDescription ?? "",
                    JobDescriptionEn = dto.JobDescriptionEn ?? "",
                    JobResponsibilities = dto.JobResponsibilities ?? "",
                    JobResponsibilitiesEn = dto.JobResponsibilitiesEn ?? "",
                    NoticePeriod = dto.NoticePeriod,
                    NoticePeriodDate = dto.NoticePeriodDate ?? null,
                    AdvertisementStartDate = dto.AdvertisementStartDate,
                    AdvertisementEndDate = dto.AdvertisementEndDate,
                    Nationality = dto.Nationality,
                    Salary = dto.Salary,
                    MinimumSalary = dto.MinimumSalary ?? 0,
                    MaximumSalary = dto.MaximumSalary ?? 0,
                    TeacherGender = dto.TeacherGender,
                    YearsExperience = dto.YearsExperience,
                    WorkShedule = dto.WorkShedule,
                    WorkStartTime = dto.WorkStartTime,
                    WorkEndTime = dto.WorkEndTime,
                    LKAdministrativePositionId = dto.LKAdministrativePositionId,
                    LKTeacherLevelId = dto.LKTeacherLevelId,
                    JobAdvertismentTechnicalSkills = dto.JobAdvertismentTechnicalSkillsDto?.Select(ts => new JobAdvertismentTechnicalSkills
                    {
                        TechnicalApp = new TechnicalApp
                        {
                            Name = ts.TechnicalAppName
                        }
                    }).ToList() ?? new List<JobAdvertismentTechnicalSkills>(),
                    JobAdvertismentPersonalSkills = dto.JobAdvertismentPersonalSkillsDto?.Select(ps => new JobAdvertismentPersonalSkills
                    {
                        PersonalSkills = new PersonalSkills
                        {
                            Name = ps.PersonalSkillName
                        }
                    }).ToList() ?? new List<JobAdvertismentPersonalSkills>(),
                };

                foreach (var mat in dto.JobAdvertismentMaterialDto ?? Enumerable.Empty<CreateJobAdvertismentMaterialDto>())
                {
                    job.JobAdvertismentMaterials.Add(new Domain.Entities.School.JobAdvertismentMaterial
                    {
                        MaterialId = mat.MaterialId
                    });
                }

                foreach (var c in dto.JobAdvertisementCountryDto ?? Enumerable.Empty<CreateJobAdvertisementCountryDto>())
                {
                    job.JobAdvertisementCountries.Add(new JobAdvertisementCountry
                    {
                        LKCountryId = c.LKCountryId
                    });
                }

                foreach (var q in dto.JobAdvertisementQualificationDto ?? Enumerable.Empty<CreateJobAdvertisementQualificationDto>())
                {
                    job.JobAdvertisementQualifications.Add(new JobAdvertisementQualification
                    {
                        LKQualificationId = q.LKQualificationId
                    });
                }

                foreach (var s in dto.JobAdvertisementSchoolStageDto ?? Enumerable.Empty<CreateJobAdvertisementSchoolStageDto>())
                {
                    job.JobAdvertisementSchoolStage.Add(new JobAdvertisementSchoolStage
                    {
                        LKSchoolStageId = s.LKSchoolStageId
                    });
                }

                foreach (var l in dto.JobAdvertisementLanguageDto ?? Enumerable.Empty<CreateJobAdvertisementLanguageDto>())
                {
                    job.JobAdvertisementLanguages.Add(new JobAdvertisementLanguage
                    {
                        LKLanguageId = l.LKLanguageId,
                        LKLanguageLevelId = l.LKLanguageLevelId
                    });
                }

                foreach (var b in dto.JobAdvertisementJobBenefitDto ?? Enumerable.Empty<CreateJobAdvertisementJobBenefitDto>())
                {
                    job.JobAdvertisementLKJobBenefit.Add(new JobAdvertisementJobBenefit
                    {
                        LKJobBenefitId = b.LKJobBenefitId
                    });
                }

                await _unitOfWork.Repository<JobAdvertisement>().AddAsync(job);

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                var result = await _mediator.Send(new GetJobAdvertismentByIdQuery { Id = job.Id });
                return ResponseResult<JobAdvertismentDto>.Success(result.Data, _localizer["ADDED_SUCCESSFULY"]);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}