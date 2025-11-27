using GradeX.Application.Features.School.JobAdvertisment.Dto;
using GradeX.Application.Features.School.JobAdvertisment.Queries.GetById;
using GradeX.Domain.Entities.School;

namespace GradeX.Application.Features.School.JobAdvertisment.Command.Update
{
    public class UpdateJobAdvertismentCommandHandler(
        IUnitOfWork _unitOfWork,
        IMediator _mediator)
        : IRequestHandler<UpdateJobAdvertismentCommand, ResponseResult<JobAdvertismentDto>>
    {
        public async Task<ResponseResult<JobAdvertismentDto>> Handle(UpdateJobAdvertismentCommand request, CancellationToken cancellationToken)
        {
            var dto = request.requestDto;

            var job = await _unitOfWork.Repository<JobAdvertisement>()
                .GetAllAsTracking(j => j.Id == request.Id)
                .FirstOrDefaultAsync();

            if (job == null)
                return ResponseResult<JobAdvertismentDto>.Error("JobAdvertisementNotFound");

            job.Name = dto.Name;
            job.SchoolBranchesId = dto.SchoolBranchId;
            job.QualificationType = dto.QualificationType;
            job.MaterialId = dto.MaterialId;
            job.JobDescription = dto.JobDescription;
            job.JobResponsibilities = dto.JobResponsibilities;
            job.NoticePeriod = dto.NoticePeriod;
            job.NoticePeriodDate = dto.NoticePeriodDate;
            job.AdvertisementStartDate = dto.AdvertisementStartDate;
            job.AdvertisementEndDate = dto.AdvertisementEndDate;
            job.Nationality = dto.Nationality;
            job.Salary = dto.Salary;
            job.MinimumSalary = dto.MinimumSalary;
            job.MaximumSalary = dto.MaximumSalary;
            job.TeacherGender = dto.TeacherGender;
            job.YearsExperience = dto.YearsExperience;
            job.WorkShedule = dto.WorkShedule;
            job.WorkStartTime = dto.WorkStartTime;
            job.WorkEndTime = dto.WorkEndTime;
            job.LKAdministrativePositionId = dto.LKAdministrativePositionId;
            job.LKTeacherLevelId = dto.LKTeacherLevelId;

            #region GenericMethod Update
            void SyncCollection<TDb, TDto, TKey>(ICollection<TDb> dbCollection, IEnumerable<TDto> requestCollection,
                Func<TDb, TKey> dbKeySelector, Func<TDto, TKey> dtoKeySelector, Func<TDto, TDb> createEntity)
            {
                requestCollection ??= Enumerable.Empty<TDto>();

                // امسح الي مش موجود ف الريكويست
                var toRemove = dbCollection.Where(dbItem => !requestCollection.Any(r => dtoKeySelector(r).Equals(dbKeySelector(dbItem)))).ToList();
                foreach (var item in toRemove)
                    dbCollection.Remove(item);

                // ضيف الجديد
                foreach (var reqItem in requestCollection)
                {
                    if (!dbCollection.Any(dbItem => dtoKeySelector(reqItem).Equals(dbKeySelector(dbItem))))
                        dbCollection.Add(createEntity(reqItem));
                }
            }
            #endregion

            SyncCollection(job.JobAdvertisementGrade, dto.JobAdvertisementGradeDto ?? Enumerable.Empty<CreateJobAdvertisementGradeDto>(),
                db => db.GradeId, dto => dto.GradeId, dto => new JobAdvertisementGrade { GradeId = dto.GradeId });

            SyncCollection(job.JobAdvertismentMaterials, dto.JobAdvertismentMaterialDto ?? Enumerable.Empty<CreateJobAdvertismentMaterialDto>(),
                db => db.MaterialId, dto => dto.MaterialId, dto => new JobAdvertismentMaterial { MaterialId = dto.MaterialId });

            SyncCollection(job.JobAdvertisementCountries, dto.JobAdvertisementCountryDto ?? Enumerable.Empty<CreateJobAdvertisementCountryDto>(),
                db => db.LKCountryId, dto => dto.LKCountryId, dto => new JobAdvertisementCountry { LKCountryId = dto.LKCountryId });

            SyncCollection(job.JobAdvertisementQualifications, dto.JobAdvertisementQualificationDto ?? Enumerable.Empty<CreateJobAdvertisementQualificationDto>(),
                db => db.LKQualificationId, dto => dto.LKQualificationId, dto => new JobAdvertisementQualification { LKQualificationId = dto.LKQualificationId });

            SyncCollection(job.JobAdvertisementSchoolStage, dto.JobAdvertisementSchoolStageDto ?? Enumerable.Empty<CreateJobAdvertisementSchoolStageDto>(),
                db => db.LKSchoolStageId, dto => dto.LKSchoolStageId, dto => new JobAdvertisementSchoolStage { LKSchoolStageId = dto.LKSchoolStageId });

            SyncCollection(job.JobAdvertisementLanguages, dto.JobAdvertisementLanguageDto ?? Enumerable.Empty<CreateJobAdvertisementLanguageDto>(),
                db => (db.LKLanguageId, db.LKLanguageLevelId), dto => (dto.LKLanguageId, dto.LKLanguageLevelId),
                dto => new JobAdvertisementLanguage { LKLanguageId = dto.LKLanguageId, LKLanguageLevelId = dto.LKLanguageLevelId });

            SyncCollection(job.JobAdvertisementLKJobBenefit, dto.JobAdvertisementJobBenefitDto ?? Enumerable.Empty<CreateJobAdvertisementJobBenefitDto>(),
                db => db.LKJobBenefitId, dto => dto.LKJobBenefitId, dto => new JobAdvertisementJobBenefit { LKJobBenefitId = dto.LKJobBenefitId });

            SyncCollection(job.JobAdvertismentTechnicalSkills, dto.JobAdvertismentTechnicalSkillsDto ?? Enumerable.Empty<CreateJobAdvertismentTechnicalSkillsDto>(),
                db => db.TechnicalApp.Name, dto => dto.TechnicalAppName,
                dto => new JobAdvertismentTechnicalSkills { TechnicalApp = new TechnicalApp { Name = dto.TechnicalAppName } });

            SyncCollection(job.JobAdvertismentPersonalSkills, dto.JobAdvertismentPersonalSkillsDto ?? Enumerable.Empty<CreateJobAdvertismentPersonalSkillsDto>(),
                db => db.PersonalSkills.Name, dto => dto.PersonalSkillName,
                dto => new JobAdvertismentPersonalSkills { PersonalSkills = new PersonalSkills { Name = dto.PersonalSkillName } });

            await _unitOfWork.Repository<JobAdvertisement>().UpdateAsync(job);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var result = await _mediator.Send(new GetJobAdvertismentByIdQuery { Id = job.Id });
            return ResponseResult<JobAdvertismentDto>.Success(result.Data);
        }
    }
}