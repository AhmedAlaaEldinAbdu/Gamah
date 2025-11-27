using GradeX.Application.Features.School.JobAdvertisment.Dto;

namespace GradeX.Application.Features.School.JobAdvertisment.Command.Update
{
    public class UpdateJobAdvertismentValidator : AbstractValidator<UpdateJobAdvertismentCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateJobAdvertismentValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;


            When(x => x.requestDto != null, () =>
            {
                RuleFor(x => x.requestDto.Name)
                    .NotEmpty().WithMessage("JobNameIsRequired");

                RuleFor(x => x.requestDto.SchoolBranchId)
                    .NotEmpty().WithMessage("SchoolBranchIsRequired")
                    .MustAsync(async (id, cancellation) =>
                    {
                        return await _unitOfWork.Repository<Domain.Entities.School.SchoolBranches>()
                            .ExistsAsync(id);
                    }).WithMessage("InvalidSchoolBranchId");

                RuleFor(x => x.requestDto.MaterialId)
                    .NotEmpty().WithMessage("MaterialIdIsRequired")
                    .MustAsync(async (id, cancellation) =>
                    {
                        return await _unitOfWork.Repository<Domain.Entities.Education.Material>()
                            .ExistsAsync(id);
                    }).WithMessage("InvalidMaterialId");

                RuleForEach(x => x.requestDto.JobAdvertismentMaterialDto)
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
                RuleFor(x => x.requestDto.LKAdministrativePositionId)
                    .NotEmpty().WithMessage("AdministrativePositionIsRequired.")
                    .MustAsync(async (id, cancellation) =>
                    {
                        return await _unitOfWork.LKRepository<Domain.Entities.LookUps.LKAdministrativePosition>()
                            .ExistsAsync(id);
                    })
                    .When(x => x.requestDto.QualificationType == QualificationType.Administrative)
                    .WithMessage("InvalidAdministrativePositionId");

                // لو النوع تعليمي، TeacherLevel مطلوب
                RuleFor(x => x.requestDto.LKTeacherLevelId)
                    .NotEmpty().WithMessage("TeacherLevelIsRequired")
                    .MustAsync(async (id, cancellation) =>
                    {
                        return await _unitOfWork.LKRepository<Domain.Entities.LookUps.LKTeacherLevel>()
                            .ExistsAsync(id);
                    })
                    .When(x => x.requestDto.QualificationType == QualificationType.Teaching)
                    .WithMessage("InvalidTeacherLevelId");


                RuleForEach(x => x.requestDto.JobAdvertisementGradeDto ?? Enumerable.Empty<CreateJobAdvertisementGradeDto>())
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

                RuleForEach(x => x.requestDto.JobAdvertismentTechnicalSkillsDto ?? Enumerable.Empty<CreateJobAdvertismentTechnicalSkillsDto>())
                    .ChildRules(ts =>
                    {
                        ts.RuleFor(t => t.TechnicalAppName)
                            .NotEmpty().WithMessage("TechnicalSkillNameIsRequired");
                    });

                RuleForEach(x => x.requestDto.JobAdvertismentPersonalSkillsDto ?? Enumerable.Empty<CreateJobAdvertismentPersonalSkillsDto>())
                    .ChildRules(ps =>
                    {
                        ps.RuleFor(p => p.PersonalSkillName)
                            .NotEmpty().WithMessage("PersonalSkillNameIsRequired");
                    });

                RuleFor(x => x.requestDto.JobAdvertisementCountryDto)
                .NotEmpty()
                .When(x => x.requestDto.Nationality == Nationality.DeterminNationality)
                .WithMessage("YouMustSelectCountriesWhenNationalityIsDeterminNationality");

                RuleFor(x => x.requestDto.MinimumSalary)
                .NotNull()
                .GreaterThan(0)
                .When(x => x.requestDto.Salary == Salary.Approximate)
                .WithMessage("MinimumSalaryIsRequiredWhenSalaryIsApproximate.");

                RuleFor(x => x.requestDto.MaximumSalary)
                    .NotNull()
                    .GreaterThan(dto => dto.requestDto.MinimumSalary)
                    .When(x => x.requestDto.Salary == Salary.Approximate)
                    .WithMessage("MaximumSalaryMustBeGreaterThanMinimumSalaryWhenSalaryIsApproximate.");

                RuleFor(x => x.requestDto.NoticePeriodDate)
                .NotNull().WithMessage("NoticePeriodDateIsRequiredWhenNoticePeriodIsDeterminDate")
                .Must(date => date >= DateTime.Today)
                .WithMessage("NoticePeriodDateCannotBeInThePast")
                .When(x => x.requestDto.NoticePeriod == NoticePeriod.DeterminDate);


                RuleFor(x => x.requestDto.AdvertisementEndDate)
                    .GreaterThan(x => x.requestDto.AdvertisementStartDate)
                    .WithMessage("AdvertisementEndDateMustBeAfterAdvertisementStartDate");

                RuleFor(x => x.requestDto.WorkEndTime)
                    .GreaterThan(x => x.requestDto.WorkStartTime)
                    .WithMessage("WorkEndTimeMustBeAfterWorkStartTime");
            });
        }
    }
}