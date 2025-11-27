using GradeX.Application.Features.School.JobAdvertisment.Dto;
using GradeX.Application.Features.School.JobAdvertisment.Queries.GetById;
using GradeX.Domain.Entities.School;

namespace GradeX.Application.Features.School.JobAdvertisment.Command.Create
{
    public class CreateJobAdvertismentCommandHandler(
        IUnitOfWork _unitOfWork,
        IMediator _mediator)
        : IRequestHandler<CreateJobAdvertismentCommand, ResponseResult<JobAdvertismentDto>>
    {
        public async Task<ResponseResult<JobAdvertismentDto>> Handle(
            CreateJobAdvertismentCommand request,
            CancellationToken cancellationToken)
        {
            var dto = request.CreateJobAdvertismentDto;

            var job = new JobAdvertisement
            {
                Name = dto.Name,
                SchoolBranchesId = dto.SchoolBranchId,
                QualificationType = dto.QualificationType,
                MaterialId = dto.MaterialId,
                JobDescription = dto.JobDescription,
                JobResponsibilities = dto.JobResponsibilities,
                NoticePeriod = dto.NoticePeriod,
                NoticePeriodDate = dto.NoticePeriodDate,
                AdvertisementStartDate = dto.AdvertisementStartDate,
                AdvertisementEndDate = dto.AdvertisementEndDate,
                Nationality = dto.Nationality,
                Salary = dto.Salary,
                MinimumSalary = dto.MinimumSalary,
                MaximumSalary = dto.MaximumSalary,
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

            foreach (var grade in dto.JobAdvertisementGradeDto ?? Enumerable.Empty<CreateJobAdvertisementGradeDto>())
            {
                job.JobAdvertisementGrade.Add(new Domain.Entities.School.JobAdvertisementGrade
                {
                    GradeId = grade.GradeId
                });
            }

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
            return ResponseResult<JobAdvertismentDto>.Success(result.Data);
        }
    }
}