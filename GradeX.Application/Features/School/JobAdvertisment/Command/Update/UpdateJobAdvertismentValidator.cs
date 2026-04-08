namespace GradeX.Application.Features.School.JobAdvertisment.Command.Update
{
    public class UpdateJobAdvertismentValidator : AbstractValidator<UpdateJobAdvertismentCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateJobAdvertismentValidator(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _localizer)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.requestDto.Name)
               .NotEmpty().WithMessage(_localizer["NAME_AR_REQUIRED"])
               .Matches(@"^[\u0600-\u06FF\s]+$")
               .WithMessage(_localizer["NAME_MUST_BE_ARABIC"]);

            RuleFor(x => x.requestDto.NameEn)
                .NotEmpty().WithMessage(_localizer["NAME_EN_REQUIRED"])
                .Matches(@"^[A-Za-z\s]+$")
                .WithMessage(_localizer["NAME_MUST_BE_ENGLISH"]);

            RuleFor(x => x.requestDto.JobDescription)
               .NotEmpty().WithMessage(_localizer["JobDescription_REQUIRED"])
               .Matches(@"^[\u0600-\u06FF\s]+$")
               .WithMessage(_localizer["JobDescription_MUST_BE_ARABIC"]);

            RuleFor(x => x.requestDto.JobDescriptionEn)
                .NotEmpty().WithMessage(_localizer["JobDescriptionEn_REQUIRED"])
                .Matches(@"^[A-Za-z\s]+$")
                .WithMessage(_localizer["JobDescriptionEn_MUST_BE_ENGLISH"]);

            RuleFor(x => x.requestDto.JobResponsibilities)
               .NotEmpty().WithMessage(_localizer["JobResponsibilities_REQUIRED"])
               .Matches(@"^[\u0600-\u06FF\s]+$")
               .WithMessage(_localizer["JobResponsibilities_MUST_BE_ARABIC"]);

            RuleFor(x => x.requestDto.JobResponsibilitiesEn)
                .NotEmpty().WithMessage(_localizer["JobResponsibilitiesEn_REQUIRED"])
                .Matches(@"^[A-Za-z\s]+$")
                .WithMessage(_localizer["JobResponsibilitiesEn_MUST_BE_ENGLISH"]);

            RuleFor(x => x.requestDto)
                .NotNull().WithMessage(_localizer["UpdateJobAdvertismentDtoRequired"])
                .DependentRules(() =>
                {
                    // اسم الإعلان
                    RuleFor(x => x.requestDto.Name)
                        .NotEmpty().WithMessage(_localizer["JobNameRequired"]);

                    // الفرع
                    RuleFor(x => x.requestDto.SchoolBranchId)
                        .NotEmpty().WithMessage(_localizer["SCHOOL_BRANCH_REQUIRED"])
                        .MustAsync(async (id, _) =>
                            await _unitOfWork.Repository<Domain.Entities.School.SchoolBranches>()
                                .ExistsAsync(id))
                        .WithMessage(_localizer["InvalidSchoolBranch"]);

                    // المادة الأساسية
                    //RuleFor(x => x.requestDto.MaterialId)
                    //    .NotEmpty().WithMessage("MaterialIdIsRequired")
                    //    .MustAsync(async (id, _) =>
                    //        await _unitOfWork.Repository<Domain.Entities.Education.Material>()
                    //            .ExistsAsync(id))
                    //    .WithMessage("InvalidMaterialId");

                    // المواد المضافة
                    RuleForEach(x => x.requestDto.JobAdvertismentMaterialDto)
                        .ChildRules(mat =>
                        {
                            mat.RuleFor(m => m.MaterialId)
                                .NotEmpty().WithMessage(_localizer["MaterialRequired"])
                                .MustAsync(async (id, _) =>
                                    await _unitOfWork.Repository<Domain.Entities.Education.Material>()
                                        .ExistsAsync(id))
                                .WithMessage(_localizer["InvalidMaterial"]);
                        })
                        .When(x => x.requestDto.JobAdvertismentMaterialDto != null);

                    // النوع الإداري
                    RuleFor(x => x.requestDto.LKAdministrativePositionId)
                        .NotEmpty().WithMessage(_localizer["AdministrativePositionRequired"])
                        .When(x => x.requestDto.QualificationType == QualificationType.Administrative);

                    RuleFor(x => x.requestDto.LKAdministrativePositionId)
                        .MustAsync(async (id, _) =>
                            id.HasValue &&
                            await _unitOfWork
                                .LKRepository<Domain.Entities.LookUps.LKAdministrativePosition>()
                                .ExistsAsync(id.Value))
                        .When(x =>
                            x.requestDto.QualificationType == QualificationType.Administrative &&
                            x.requestDto.LKAdministrativePositionId.HasValue)
                        .WithMessage(_localizer["InvalidAdministrativePosition"]);

                    // النوع التعليمي
                    RuleFor(x => x.requestDto.LKTeacherLevelId)
                        .NotEmpty().WithMessage(_localizer["TeacherLevelRequired"])
                        .When(x => x.requestDto.QualificationType == QualificationType.Teaching);

                    RuleFor(x => x.requestDto.LKTeacherLevelId)
                        .MustAsync(async (id, _) =>
                            id.HasValue &&
                            await _unitOfWork
                                .LKRepository<Domain.Entities.LookUps.LKTeacherLevel>()
                                .ExistsAsync(id.Value))
                        .When(x =>
                            x.requestDto.QualificationType == QualificationType.Teaching &&
                            x.requestDto.LKTeacherLevelId.HasValue)
                        .WithMessage(_localizer["InvalidTeacherLevel"]);

                    // المهارات التقنية
                    RuleForEach(x => x.requestDto.JobAdvertismentTechnicalSkillsDto)
                        .ChildRules(ts =>
                        {
                            ts.RuleFor(t => t.TechnicalAppName)
                                .NotEmpty().WithMessage(_localizer["TechnicalSkillNameRequired"]);
                        })
                        .When(x => x.requestDto.JobAdvertismentTechnicalSkillsDto != null);

                    // المهارات الشخصية
                    RuleForEach(x => x.requestDto.JobAdvertismentPersonalSkillsDto)
                        .ChildRules(ps =>
                        {
                            ps.RuleFor(p => p.PersonalSkillName)
                                .NotEmpty().WithMessage(_localizer["PersonalSkillNameRequired"]);
                        })
                        .When(x => x.requestDto.JobAdvertismentPersonalSkillsDto != null);

                    // الجنسيات
                    RuleFor(x => x.requestDto.JobAdvertisementCountryDto)
                        .NotEmpty()
                        .When(x => x.requestDto.Nationality == Nationality.DeterminNationality)
                        .WithMessage(_localizer["YouMustSelectCountriesWhenNationalityIsDeterminNationality"]);

                    // الحد الأدنى للراتب
                    RuleFor(x => x.requestDto.MinimumSalary)
                        .NotNull().WithMessage(_localizer["MinimumSalaryIsRequiredWhenSalaryIsApproximate"])
                        .GreaterThan(0)
                        .When(x => x.requestDto.Salary == Salary.Approximate);

                    // الحد الأقصى للراتب
                    RuleFor(x => x.requestDto.MaximumSalary)
                        .NotNull().WithMessage(_localizer["MaximumSalaryIsRequiredWhenSalaryIsApproximate"])
                        .GreaterThan(dto => dto.requestDto.MinimumSalary)
                        .When(x => x.requestDto.Salary == Salary.Approximate)
                        .WithMessage(_localizer["MaximumSalaryMustBeGreaterThanMinimumSalaryWhenSalaryIsApproximate"]);

                    // فترة الإشعار
                    RuleFor(x => x.requestDto.NoticePeriodDate)
                        .NotNull().WithMessage(_localizer["NoticePeriodDateIsRequiredWhenNoticePeriodIsDeterminDate"])
                        .Must(date => date == null || date >= DateTime.Today)
                        .When(x => x.requestDto.NoticePeriod == NoticePeriod.DeterminDate)
                        .WithMessage(_localizer["NoticePeriodDateCannotBeInThePast"]);

                    // تاريخ نهاية الإعلان
                    RuleFor(x => x.requestDto.AdvertisementEndDate)
                        .GreaterThan(dto => dto.requestDto.AdvertisementStartDate)
                        .WithMessage(_localizer["AdvertisementEndDateMustBeAfterAdvertisementStartDate"]);

                    // وقت انتهاء العمل
                    RuleFor(x => x.requestDto.WorkEndTime)
                        .GreaterThan(dto => dto.requestDto.WorkStartTime)
                        .WithMessage(_localizer["WorkEndTimeMustBeAfterWorkStartTime"]);
                });
        }
    }
}