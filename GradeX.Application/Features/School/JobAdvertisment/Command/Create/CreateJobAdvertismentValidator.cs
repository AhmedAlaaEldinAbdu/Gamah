using GradeX.Application.Features.School.JobAdvertisment.Dto;

namespace GradeX.Application.Features.School.JobAdvertisment.Command.Create
{
    public class CreateJobAdvertismentValidator
        : AbstractValidator<CreateJobAdvertismentCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateJobAdvertismentValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork=unitOfWork;

            RuleFor(x => x.CreateJobAdvertismentDto.Name)
                .NotEmpty().WithMessage("JobNameIsRequired");

            RuleFor(x => x.CreateJobAdvertismentDto.SchoolBranchId)
                   .NotEmpty().WithMessage("SchoolBranchIsRequired")
                   .MustAsync(async (id, cancellation) =>
                   {
                       return await _unitOfWork.Repository<Domain.Entities.School.SchoolBranches>()
                           .ExistsAsync(id);
                   }).WithMessage("InvalidSchoolBranchId");

            RuleFor(x => x.CreateJobAdvertismentDto.MaterialId)
                   .NotEmpty().WithMessage("MaterialIdIsRequired")
                   .MustAsync(async (id, cancellation) =>
                   {
                       return await _unitOfWork.Repository<Domain.Entities.Education.Material>()
                           .ExistsAsync(id);
                   }).WithMessage("InvalidMaterialId");

            RuleForEach(x => x.CreateJobAdvertismentDto.JobAdvertismentMaterialDto)
                    .ChildRules(mat =>
                    {
                        mat.RuleFor(m => m.MaterialId)
                            .NotEmpty().WithMessage("MaterialIsRequired")
                            .MustAsync(async (id, cancellation) =>
                            {
                                return await _unitOfWork.Repository<Domain.Entities.Education.Material>()
                                    .ExistsAsync(id);
                            })
                            .WithMessage("InvalidMaterialId");
                    });

            // لو النوع إداري، AdministrativePosition مطلوب
            RuleFor(x => x.CreateJobAdvertismentDto.LKAdministrativePositionId)
                .NotEmpty().WithMessage("AdministrativePositionIsRequired.")
                .MustAsync(async (id, cancellation) =>
                {
                    return await _unitOfWork.LKRepository<Domain.Entities.LookUps.LKAdministrativePosition>()
                        .ExistsAsync(id);
                })
                .When(x => x.CreateJobAdvertismentDto.QualificationType == QualificationType.Administrative)
                .WithMessage("InvalidAdministrativePositionId");

            // لو النوع تعليمي، TeacherLevel مطلوب
            RuleFor(x => x.CreateJobAdvertismentDto.LKTeacherLevelId)
                .NotEmpty().WithMessage("TeacherLevelIsRequired")
                .MustAsync(async (id, cancellation) =>
                {
                    return await _unitOfWork.LKRepository<Domain.Entities.LookUps.LKTeacherLevel>()
                        .ExistsAsync(id);
                })
                .When(x => x.CreateJobAdvertismentDto.QualificationType == QualificationType.Teaching)
                .WithMessage("InvalidTeacherLevelId");

            RuleForEach(x => x.CreateJobAdvertismentDto.JobAdvertisementGradeDto ?? Enumerable.Empty<CreateJobAdvertisementGradeDto>())
                   .ChildRules(grade =>
                   {
                       grade.RuleFor(g => g.GradeId)
                           .NotEmpty().WithMessage("GradeIsRequired")
                           .MustAsync(async (id, cancellation) =>
                           {
                               return await _unitOfWork.Repository<Domain.Entities.Education.Grade>()
                                   .ExistsAsync(id);
                           }).WithMessage("InvalidGradeId");
                   });

            RuleForEach(x => x.CreateJobAdvertismentDto.JobAdvertismentTechnicalSkillsDto ?? Enumerable.Empty<CreateJobAdvertismentTechnicalSkillsDto>())
                .ChildRules(ts =>
                {
                    ts.RuleFor(t => t.TechnicalAppName)
                        .NotEmpty().WithMessage("TechnicalSkillNameIsRequired");
                });

            RuleForEach(x => x.CreateJobAdvertismentDto.JobAdvertismentPersonalSkillsDto ?? Enumerable.Empty<CreateJobAdvertismentPersonalSkillsDto>())
                .ChildRules(ps =>
                {
                    ps.RuleFor(p => p.PersonalSkillName)
                        .NotEmpty().WithMessage("PersonalSkillNameIsRequired");
                });


            RuleFor(x => x.CreateJobAdvertismentDto.JobAdvertisementCountryDto)
                .NotEmpty()
                .When(x => x.CreateJobAdvertismentDto.Nationality == Nationality.DeterminNationality)
                .WithMessage("YouMustSelectCountriesWhenNationalityIsDeterminNationality");

            RuleFor(x => x.CreateJobAdvertismentDto.MinimumSalary)
                .NotNull()
                .GreaterThan(0)
                .When(x => x.CreateJobAdvertismentDto.Salary == Salary.Approximate)
                .WithMessage("MinimumSalaryIsRequiredWhenSalaryIsApproximate.");

            RuleFor(x => x.CreateJobAdvertismentDto.MaximumSalary)
                .NotNull()
                .GreaterThan(dto => dto.CreateJobAdvertismentDto.MinimumSalary)
                .When(x => x.CreateJobAdvertismentDto.Salary == Salary.Approximate)
                .WithMessage("MaximumSalaryMustBeGreaterThanMinimumSalaryWhenSalaryIsApproximate.");

            RuleFor(x => x.CreateJobAdvertismentDto.NoticePeriodDate)
                .NotNull()
                .When(x => x.CreateJobAdvertismentDto.NoticePeriod == NoticePeriod.DeterminDate)
                .WithMessage("NoticePeriodDateIsRequiredWhenNoticePeriodIsDeterminDate.");


            RuleFor(x => x.CreateJobAdvertismentDto.AdvertisementEndDate)
                .GreaterThan(dto => dto.CreateJobAdvertismentDto.AdvertisementStartDate)
                .WithMessage("AdvertisementEndDateMustBeAfterAdvertisementStartDate");

            RuleFor(x => x.CreateJobAdvertismentDto.WorkEndTime)
                .GreaterThan(dto => dto.CreateJobAdvertismentDto.WorkStartTime)
                .WithMessage("WorkEndTimeMustBeAfterWorkStartTime");
        }
    }
}