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
                TechnicalSkills = dto.TechnicalSkills,
                PersonalSkills = dto.PersonalSkills,
                LKAdministrativePositionId = dto.LKAdministrativePositionId,
                LKTeacherLevelId = dto.LKTeacherLevelId
            };

            if (dto.JobAdvertisementGradeDto?.Any() == true)
            {
                foreach (var grade in dto.JobAdvertisementGradeDto)
                {
                    job.JobAdvertisementGrade.Add(new Domain.Entities.School.JobAdvertisementGrade
                    {
                        Id = Guid.NewGuid(),
                        JobAdvertisementId = job.Id,
                        GradeId = grade.GradeId
                    });
                }
            }

            if (dto.JobAdvertismentMaterialDto?.Any() == true)
            {
                foreach (var mat in dto.JobAdvertismentMaterialDto)
                {
                    job.JobAdvertismentMaterials.Add(new Domain.Entities.School.JobAdvertismentMaterial
                    {
                        MaterialId = mat.MaterialId
                    });
                }
            }

            if (dto.JobAdvertisementCountryDto?.Any() == true)
            {
                foreach (var c in dto.JobAdvertisementCountryDto)
                {
                    job.JobAdvertisementCountries.Add(new JobAdvertisementCountry
                    {
                        LKCountryId = c.LKCountryId
                    });
                }
            }

            if (dto.JobAdvertisementQualificationDto?.Any() == true)
            {
                foreach (var q in dto.JobAdvertisementQualificationDto)
                {
                    job.JobAdvertisementQualifications.Add(new JobAdvertisementQualification
                    {
                        LKQualificationId = q.LKQualificationId
                    });
                }
            }

            if (dto.JobAdvertisementSchoolStageDto?.Any()==true)
            {
                foreach (var s in dto.JobAdvertisementSchoolStageDto)
                {
                    job.JobAdvertisementSchoolStage.Add(new JobAdvertisementSchoolStage
                    {
                        LKSchoolStageId = s.LKSchoolStageId
                    });
                }
            }

            if (dto.JobAdvertisementLanguageDto?.Any() == true)
            {
                foreach (var l in dto.JobAdvertisementLanguageDto)
                {
                    job.JobAdvertisementLanguages.Add(new JobAdvertisementLanguage
                    {
                        LKLanguageId = l.LKLanguageId,
                        LKLanguageLevelId = l.LKLanguageLevelId
                    });
                }
            }

            if (dto.JobAdvertisementJobBenefitDto?.Any() == true)
            {
                foreach (var b in dto.JobAdvertisementJobBenefitDto)
                {
                    job.JobAdvertisementLKJobBenefit.Add(new JobAdvertisementJobBenefit
                    {
                        LKJobBenefitId = b.LKJobBenefitId
                    });
                }
            }

            await _unitOfWork.Repository<JobAdvertisement>().AddAsync(job);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var result = await _mediator.Send(new GetJobAdvertismentByIdQuery { Id = job.Id });
            return ResponseResult<JobAdvertismentDto>.Success(result.Data);
        }
    }
}