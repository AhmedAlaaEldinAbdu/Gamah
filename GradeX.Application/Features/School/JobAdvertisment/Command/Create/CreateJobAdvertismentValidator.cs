namespace GradeX.Application.Features.School.JobAdvertisment.Command.Create
{
    public class CreateJobAdvertismentValidator : AbstractValidator<CreateJobAdvertismentCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateJobAdvertismentValidator(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _localizer)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.CreateJobAdvertismentDto.Name)
                .NotEmpty().WithMessage(_localizer["NAME_AR_REQUIRED"])
                .Matches(@"^[\u0600-\u06FF\s]+$")
                .WithMessage(_localizer["NAME_MUST_BE_ARABIC"]);

            RuleFor(x => x.CreateJobAdvertismentDto.NameEn)
                .NotEmpty().WithMessage(_localizer["NAME_EN_REQUIRED"])
                .Matches(@"^[A-Za-z\s]+$")
                .WithMessage(_localizer["NAME_MUST_BE_ENGLISH"]);

            RuleFor(x => x.CreateJobAdvertismentDto.JobDescription)
               .NotEmpty().WithMessage(_localizer["JobDescription_REQUIRED"])
               .Matches(@"^[\u0600-\u06FF\s]+$")
               .WithMessage(_localizer["JobDescription_MUST_BE_ARABIC"]);

            RuleFor(x => x.CreateJobAdvertismentDto.JobDescriptionEn)
                .NotEmpty().WithMessage(_localizer["JobDescriptionEn_REQUIRED"])
                .Matches(@"^[A-Za-z\s]+$")
                .WithMessage(_localizer["JobDescriptionEn_MUST_BE_ENGLISH"]);

            RuleFor(x => x.CreateJobAdvertismentDto.JobResponsibilities)
               .NotEmpty().WithMessage(_localizer["JobResponsibilities_REQUIRED"])
               .Matches(@"^[\u0600-\u06FF\s]+$")
               .WithMessage(_localizer["JobResponsibilities_MUST_BE_ARABIC"]);

            RuleFor(x => x.CreateJobAdvertismentDto.JobResponsibilitiesEn)
                .NotEmpty().WithMessage(_localizer["JobResponsibilitiesEn_REQUIRED"])
                .Matches(@"^[A-Za-z\s]+$")
                .WithMessage(_localizer["JobResponsibilitiesEn_MUST_BE_ENGLISH"]);

            // التأكد إن DTO موجود
            RuleFor(x => x.CreateJobAdvertismentDto)
                .NotNull().WithMessage(_localizer["CreateJobAdvertismentDtoRequired"])
                .DependentRules(() =>
                {
                    // اسم الإعلان
                    RuleFor(x => x.CreateJobAdvertismentDto.Name)
                        .NotEmpty().WithMessage(_localizer["JobNameRequired"]);

                    // الفرع
                    RuleFor(x => x.CreateJobAdvertismentDto.SchoolBranchId)
                        .NotEmpty().WithMessage(_localizer["SCHOOL_BRANCH_REQUIRED"])
                        .MustAsync(async (id, cancellation) =>
                            await _unitOfWork.Repository<Domain.Entities.School.SchoolBranches>()
                                .ExistsAsync(id))
                        .WithMessage(_localizer["InvalidSchoolBranch"]);

                    // المادة
                    //RuleFor(x => x.CreateJobAdvertismentDto.MaterialId)
                    //    .NotEmpty().WithMessage("MaterialIdIsRequired")
                    //    .MustAsync(async (id, cancellation) =>
                    //        await _unitOfWork.Repository<Domain.Entities.Education.Material>()
                    //            .ExistsAsync(id))
                    //    .WithMessage("InvalidMaterialId");

                    // المواد المضافة
                    RuleForEach(x => x.CreateJobAdvertismentDto.JobAdvertismentMaterialDto)
                        .ChildRules(mat =>
                        {
                            mat.RuleFor(m => m.MaterialId)
                                .NotEmpty().WithMessage(_localizer["MaterialRequired"])
                                .MustAsync(async (id, cancellation) =>
                                    await _unitOfWork.Repository<Domain.Entities.Education.Material>()
                                        .ExistsAsync(id))
                                .WithMessage(_localizer["InvalidMaterial"]);
                        })
                        .When(x => x.CreateJobAdvertismentDto?.JobAdvertismentMaterialDto != null);

                    // النوع الإداري
                    RuleFor(x => x.CreateJobAdvertismentDto.LKAdministrativePositionId)
                        .NotEmpty().WithMessage(_localizer["AdministrativePositionRequired"])
                        .MustAsync(async (id, cancellation) =>
                            await _unitOfWork.LKRepository<Domain.Entities.LookUps.LKAdministrativePosition>()
                                .ExistsAsync(id.Value))
                        .When(x => x.CreateJobAdvertismentDto.QualificationType == QualificationType.Administrative)
                        .WithMessage(_localizer["InvalidAdministrativePosition"]);

                    // النوع التعليمي
                    RuleFor(x => x.CreateJobAdvertismentDto.LKTeacherLevelId)
                        .NotEmpty().WithMessage(_localizer["TeacherLevelRequired"])
                        .MustAsync(async (id, cancellation) =>
                            await _unitOfWork.LKRepository<Domain.Entities.LookUps.LKTeacherLevel>()
                                .ExistsAsync(id.Value))
                        .When(x => x.CreateJobAdvertismentDto.QualificationType == QualificationType.Teaching)
                        .WithMessage(_localizer["InvalidTeacherLevel"]);

                    // المهارات التقنية
                    RuleForEach(x => x.CreateJobAdvertismentDto.JobAdvertismentTechnicalSkillsDto)
                        .ChildRules(ts =>
                        {
                            ts.RuleFor(t => t.TechnicalAppName)
                                .NotEmpty().WithMessage(_localizer["TechnicalSkillNameRequired"]);
                        })
                        .When(x => x.CreateJobAdvertismentDto?.JobAdvertismentTechnicalSkillsDto != null);

                    // المهارات الشخصية
                    RuleForEach(x => x.CreateJobAdvertismentDto.JobAdvertismentPersonalSkillsDto)
                        .ChildRules(ps =>
                        {
                            ps.RuleFor(p => p.PersonalSkillName)
                                .NotEmpty().WithMessage(_localizer["PersonalSkillNameRequired"]);
                        })
                        .When(x => x.CreateJobAdvertismentDto?.JobAdvertismentPersonalSkillsDto != null);

                    // الدول عند تحديد جنسية معينة
                    RuleFor(x => x.CreateJobAdvertismentDto.JobAdvertisementCountryDto)
                        .NotEmpty()
                        .When(x => x.CreateJobAdvertismentDto.Nationality == Nationality.DeterminNationality)
                        .WithMessage(_localizer["YouMustSelectCountriesWhenNationalityIsDeterminNationality"]);

                    // الحد الأدنى للراتب
                    RuleFor(x => x.CreateJobAdvertismentDto.MinimumSalary)
                        .NotNull()
                        .GreaterThan(0)
                        .When(x => x.CreateJobAdvertismentDto.Salary == Salary.Approximate)
                        .WithMessage(_localizer["MinimumSalaryIsRequiredWhenSalaryIsApproximate"]);

                    // الحد الأقصى للراتب
                    RuleFor(x => x.CreateJobAdvertismentDto.MaximumSalary)
                        .NotNull()
                        .GreaterThan(dto => dto.CreateJobAdvertismentDto.MinimumSalary)
                        .When(x => x.CreateJobAdvertismentDto.Salary == Salary.Approximate)
                        .WithMessage(_localizer["MaximumSalaryMustBeGreaterThanMinimumSalaryWhenSalaryIsApproximate"]);

                    // تاريخ فترة الإشعار
                    RuleFor(x => x.CreateJobAdvertismentDto.NoticePeriodDate)
                        .NotNull()
                        .When(x => x.CreateJobAdvertismentDto.NoticePeriod == NoticePeriod.DeterminDate)
                        .WithMessage(_localizer["NoticePeriodDateIsRequiredWhenNoticePeriodIsDeterminDate"]);

                    // تاريخ نهاية الإعلان
                    RuleFor(x => x.CreateJobAdvertismentDto.AdvertisementEndDate)
                        .GreaterThan(dto => dto.CreateJobAdvertismentDto.AdvertisementStartDate)
                        .WithMessage(_localizer["AdvertisementEndDateMustBeAfterAdvertisementStartDate"]);

                    // وقت انتهاء العمل
                    RuleFor(x => x.CreateJobAdvertismentDto.WorkEndTime)
                        .GreaterThan(dto => dto.CreateJobAdvertismentDto.WorkStartTime)
                        .WithMessage(_localizer["WorkEndTimeMustBeAfterWorkStartTime"]);
                });
        }
    }
}