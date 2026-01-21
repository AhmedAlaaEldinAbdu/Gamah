namespace GradeX.Application.Features.School.JobAdvertisment.Command.Create
{
    public class CreateJobAdvertismentValidator : AbstractValidator<CreateJobAdvertismentCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateJobAdvertismentValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.CreateJobAdvertismentDto.Name)
                .NotEmpty().WithMessage("NAME_IS_REQUIRED")
                .Matches(@"^[\u0600-\u06FF\s]+$")
                .WithMessage("NAME_MUST_BE_ARABIC");

            RuleFor(x => x.CreateJobAdvertismentDto.NameEn)
                .NotEmpty().WithMessage("NAME_IS_REQUIRED")
                .Matches(@"^[A-Za-z\s]+$")
                .WithMessage("NAME_MUST_BE_ENGLISH");

            RuleFor(x => x.CreateJobAdvertismentDto.JobDescription)
               .NotEmpty().WithMessage("JobDescription_IS_REQUIRED")
               .Matches(@"^[\u0600-\u06FF\s]+$")
               .WithMessage("JobDescription_MUST_BE_ARABIC");

            RuleFor(x => x.CreateJobAdvertismentDto.JobDescriptionEn)
                .NotEmpty().WithMessage("JobDescriptionEn_IS_REQUIRED")
                .Matches(@"^[A-Za-z\s]+$")
                .WithMessage("JobDescriptionEn_MUST_BE_ENGLISH");

            RuleFor(x => x.CreateJobAdvertismentDto.JobResponsibilities)
               .NotEmpty().WithMessage("JobResponsibilities_IS_REQUIRED")
               .Matches(@"^[\u0600-\u06FF\s]+$")
               .WithMessage("JobResponsibilities_MUST_BE_ARABIC");

            RuleFor(x => x.CreateJobAdvertismentDto.JobResponsibilitiesEn)
                .NotEmpty().WithMessage("JobResponsibilitiesEn_IS_REQUIRED")
                .Matches(@"^[A-Za-z\s]+$")
                .WithMessage("JobResponsibilitiesEn_MUST_BE_ENGLISH");

            // التأكد إن DTO موجود
            RuleFor(x => x.CreateJobAdvertismentDto)
                .NotNull().WithMessage("CreateJobAdvertismentDtoIsRequired")
                .DependentRules(() =>
                {
                    // اسم الإعلان
                    RuleFor(x => x.CreateJobAdvertismentDto.Name)
                        .NotEmpty().WithMessage("JobNameIsRequired");

                    // الفرع
                    RuleFor(x => x.CreateJobAdvertismentDto.SchoolBranchId)
                        .NotEmpty().WithMessage("SchoolBranchIsRequired")
                        .MustAsync(async (id, cancellation) =>
                            await _unitOfWork.Repository<Domain.Entities.School.SchoolBranches>()
                                .ExistsAsync(id))
                        .WithMessage("InvalidSchoolBranchId");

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
                                .NotEmpty().WithMessage("MaterialIsRequired")
                                .MustAsync(async (id, cancellation) =>
                                    await _unitOfWork.Repository<Domain.Entities.Education.Material>()
                                        .ExistsAsync(id))
                                .WithMessage("InvalidMaterialId");
                        })
                        .When(x => x.CreateJobAdvertismentDto?.JobAdvertismentMaterialDto != null)
                        .OverridePropertyName("JobAdvertismentMaterialDto");

                    // النوع الإداري
                    RuleFor(x => x.CreateJobAdvertismentDto.LKAdministrativePositionId)
                        .NotEmpty().WithMessage("AdministrativePositionIsRequired")
                        .MustAsync(async (id, cancellation) =>
                            await _unitOfWork.LKRepository<Domain.Entities.LookUps.LKAdministrativePosition>()
                                .ExistsAsync(id.Value))
                        .When(x => x.CreateJobAdvertismentDto.QualificationType == QualificationType.Administrative)
                        .WithMessage("InvalidAdministrativePositionId");

                    // النوع التعليمي
                    RuleFor(x => x.CreateJobAdvertismentDto.LKTeacherLevelId)
                        .NotEmpty().WithMessage("TeacherLevelIsRequired")
                        .MustAsync(async (id, cancellation) =>
                            await _unitOfWork.LKRepository<Domain.Entities.LookUps.LKTeacherLevel>()
                                .ExistsAsync(id.Value))
                        .When(x => x.CreateJobAdvertismentDto.QualificationType == QualificationType.Teaching)
                        .WithMessage("InvalidTeacherLevelId");

                    // المهارات التقنية
                    RuleForEach(x => x.CreateJobAdvertismentDto.JobAdvertismentTechnicalSkillsDto)
                        .ChildRules(ts =>
                        {
                            ts.RuleFor(t => t.TechnicalAppName)
                                .NotEmpty().WithMessage("TechnicalSkillNameIsRequired");
                        })
                        .When(x => x.CreateJobAdvertismentDto?.JobAdvertismentTechnicalSkillsDto != null)
                        .OverridePropertyName("JobAdvertismentTechnicalSkillsDto");

                    // المهارات الشخصية
                    RuleForEach(x => x.CreateJobAdvertismentDto.JobAdvertismentPersonalSkillsDto)
                        .ChildRules(ps =>
                        {
                            ps.RuleFor(p => p.PersonalSkillName)
                                .NotEmpty().WithMessage("PersonalSkillNameIsRequired");
                        })
                        .When(x => x.CreateJobAdvertismentDto?.JobAdvertismentPersonalSkillsDto != null)
                        .OverridePropertyName("JobAdvertismentPersonalSkillsDto");

                    // الدول عند تحديد جنسية معينة
                    RuleFor(x => x.CreateJobAdvertismentDto.JobAdvertisementCountryDto)
                        .NotEmpty()
                        .When(x => x.CreateJobAdvertismentDto.Nationality == Nationality.DeterminNationality)
                        .WithMessage("YouMustSelectCountriesWhenNationalityIsDeterminNationality");

                    // الحد الأدنى للراتب
                    RuleFor(x => x.CreateJobAdvertismentDto.MinimumSalary)
                        .NotNull()
                        .GreaterThan(0)
                        .When(x => x.CreateJobAdvertismentDto.Salary == Salary.Approximate)
                        .WithMessage("MinimumSalaryIsRequiredWhenSalaryIsApproximate");

                    // الحد الأقصى للراتب
                    RuleFor(x => x.CreateJobAdvertismentDto.MaximumSalary)
                        .NotNull()
                        .GreaterThan(dto => dto.CreateJobAdvertismentDto.MinimumSalary)
                        .When(x => x.CreateJobAdvertismentDto.Salary == Salary.Approximate)
                        .WithMessage("MaximumSalaryMustBeGreaterThanMinimumSalaryWhenSalaryIsApproximate");

                    // تاريخ فترة الإشعار
                    RuleFor(x => x.CreateJobAdvertismentDto.NoticePeriodDate)
                        .NotNull()
                        .When(x => x.CreateJobAdvertismentDto.NoticePeriod == NoticePeriod.DeterminDate)
                        .WithMessage("NoticePeriodDateIsRequiredWhenNoticePeriodIsDeterminDate");

                    // تاريخ نهاية الإعلان
                    RuleFor(x => x.CreateJobAdvertismentDto.AdvertisementEndDate)
                        .GreaterThan(dto => dto.CreateJobAdvertismentDto.AdvertisementStartDate)
                        .WithMessage("AdvertisementEndDateMustBeAfterAdvertisementStartDate");

                    // وقت انتهاء العمل
                    RuleFor(x => x.CreateJobAdvertismentDto.WorkEndTime)
                        .GreaterThan(dto => dto.CreateJobAdvertismentDto.WorkStartTime)
                        .WithMessage("WorkEndTimeMustBeAfterWorkStartTime");
                });
        }
    }
}