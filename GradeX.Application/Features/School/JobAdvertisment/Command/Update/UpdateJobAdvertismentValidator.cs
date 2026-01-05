namespace GradeX.Application.Features.School.JobAdvertisment.Command.Update
{
    public class UpdateJobAdvertismentValidator : AbstractValidator<UpdateJobAdvertismentCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateJobAdvertismentValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.requestDto.Name)
               .NotEmpty().WithMessage("NAME_IS_REQUIRED")
               .Matches(@"^[\u0600-\u06FF\s]+$")
               .WithMessage("NAME_MUST_BE_ARABIC");

            RuleFor(x => x.requestDto.NameEn)
                .NotEmpty().WithMessage("NAME_IS_REQUIRED")
                .Matches(@"^[A-Za-z\s]+$")
                .WithMessage("NAME_MUST_BE_ENGLISH");

            RuleFor(x => x.requestDto.JobDescription)
               .NotEmpty().WithMessage("JobDescription_IS_REQUIRED")
               .Matches(@"^[\u0600-\u06FF\s]+$")
               .WithMessage("JobDescription_MUST_BE_ARABIC");

            RuleFor(x => x.requestDto.JobDescriptionEn)
                .NotEmpty().WithMessage("JobDescriptionEn_IS_REQUIRED")
                .Matches(@"^[A-Za-z\s]+$")
                .WithMessage("JobDescriptionEn_MUST_BE_ENGLISH");

            RuleFor(x => x.requestDto.JobResponsibilities)
               .NotEmpty().WithMessage("JobResponsibilities_IS_REQUIRED")
               .Matches(@"^[\u0600-\u06FF\s]+$")
               .WithMessage("JobResponsibilities_MUST_BE_ARABIC");

            RuleFor(x => x.requestDto.JobResponsibilitiesEn)
                .NotEmpty().WithMessage("JobResponsibilitiesEn_IS_REQUIRED")
                .Matches(@"^[A-Za-z\s]+$")
                .WithMessage("JobResponsibilitiesEn_MUST_BE_ENGLISH");

            RuleFor(x => x.requestDto)
                .NotNull().WithMessage("UpdateJobAdvertismentDtoIsRequired")
                .DependentRules(() =>
                {
                    // اسم الإعلان
                    RuleFor(x => x.requestDto.Name)
                        .NotEmpty().WithMessage("JobNameIsRequired");

                    // الفرع
                    RuleFor(x => x.requestDto.SchoolBranchId)
                        .NotEmpty().WithMessage("SchoolBranchIsRequired")
                        .MustAsync(async (id, _) =>
                            await _unitOfWork.Repository<Domain.Entities.School.SchoolBranches>()
                                .ExistsAsync(id))
                        .WithMessage("InvalidSchoolBranchId");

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
                                .NotEmpty().WithMessage("MaterialIsRequired")
                                .MustAsync(async (id, _) =>
                                    await _unitOfWork.Repository<Domain.Entities.Education.Material>()
                                        .ExistsAsync(id))
                                .WithMessage("InvalidMaterialId");
                        })
                        .When(x => x.requestDto.JobAdvertismentMaterialDto != null)
                        .OverridePropertyName("JobAdvertismentMaterialDto");

                    // النوع الإداري
                    RuleFor(x => x.requestDto.LKAdministrativePositionId)
                        .NotEmpty().WithMessage("AdministrativePositionIsRequired")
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
                        .WithMessage("InvalidAdministrativePositionId");

                    // النوع التعليمي
                    RuleFor(x => x.requestDto.LKTeacherLevelId)
                        .NotEmpty().WithMessage("TeacherLevelIsRequired")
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
                        .WithMessage("InvalidTeacherLevelId");

                    // المهارات التقنية
                    RuleForEach(x => x.requestDto.JobAdvertismentTechnicalSkillsDto)
                        .ChildRules(ts =>
                        {
                            ts.RuleFor(t => t.TechnicalAppName)
                                .NotEmpty().WithMessage("TechnicalSkillNameIsRequired");
                        })
                        .When(x => x.requestDto.JobAdvertismentTechnicalSkillsDto != null)
                        .OverridePropertyName("JobAdvertismentTechnicalSkillsDto");

                    // المهارات الشخصية
                    RuleForEach(x => x.requestDto.JobAdvertismentPersonalSkillsDto)
                        .ChildRules(ps =>
                        {
                            ps.RuleFor(p => p.PersonalSkillName)
                                .NotEmpty().WithMessage("PersonalSkillNameIsRequired");
                        })
                        .When(x => x.requestDto.JobAdvertismentPersonalSkillsDto != null)
                        .OverridePropertyName("JobAdvertismentPersonalSkillsDto");

                    // الجنسيات
                    RuleFor(x => x.requestDto.JobAdvertisementCountryDto)
                        .NotEmpty()
                        .When(x => x.requestDto.Nationality == Nationality.DeterminNationality)
                        .WithMessage("YouMustSelectCountriesWhenNationalityIsDeterminNationality");

                    // الحد الأدنى للراتب
                    RuleFor(x => x.requestDto.MinimumSalary)
                        .NotNull().WithMessage("MinimumSalaryIsRequiredWhenSalaryIsApproximate")
                        .GreaterThan(0)
                        .When(x => x.requestDto.Salary == Salary.Approximate);

                    // الحد الأقصى للراتب
                    RuleFor(x => x.requestDto.MaximumSalary)
                        .NotNull().WithMessage("MaximumSalaryIsRequiredWhenSalaryIsApproximate")
                        .GreaterThan(dto => dto.requestDto.MinimumSalary)
                        .When(x => x.requestDto.Salary == Salary.Approximate)
                        .WithMessage("MaximumSalaryMustBeGreaterThanMinimumSalaryWhenSalaryIsApproximate");

                    // فترة الإشعار
                    RuleFor(x => x.requestDto.NoticePeriodDate)
                        .NotNull().WithMessage("NoticePeriodDateIsRequiredWhenNoticePeriodIsDeterminDate")
                        .Must(date => date == null || date >= DateTime.Today)
                        .When(x => x.requestDto.NoticePeriod == NoticePeriod.DeterminDate)
                        .WithMessage("NoticePeriodDateCannotBeInThePast");

                    // تاريخ نهاية الإعلان
                    RuleFor(x => x.requestDto.AdvertisementEndDate)
                        .GreaterThan(dto => dto.requestDto.AdvertisementStartDate)
                        .WithMessage("AdvertisementEndDateMustBeAfterAdvertisementStartDate");

                    // وقت انتهاء العمل
                    RuleFor(x => x.requestDto.WorkEndTime)
                        .GreaterThan(dto => dto.requestDto.WorkStartTime)
                        .WithMessage("WorkEndTimeMustBeAfterWorkStartTime");
                });
        }
    }
}