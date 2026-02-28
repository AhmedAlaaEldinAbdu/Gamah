using GradeX.Application.Features.Education.AcademicSystem.Dtos;
using GradeX.Application.Features.Education.AcademicSystems.Command.UpdateAcademicSystem;

namespace GradeX.Application.Features.Education.AcademicSystem.Validation
{
    public class UpdateAcademicSystemCommandValidator : AbstractValidator<UpdateAcademicSystemCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateAcademicSystemCommandValidator(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _localizer)
        {
            _unitOfWork = unitOfWork;

            // تحقق من كل عنصر في القائمة
            RuleFor(x => x.Dto)
                .SetValidator(new AcademicSystemItemValidator(_unitOfWork, _localizer));
        }
    }

    /// <summary>
    /// Validator خاص بكل عنصر (AcademicSystemDto) داخل القائمة
    /// </summary>
    public class AcademicSystemItemValidator : AbstractValidator<AcademicSystemDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public AcademicSystemItemValidator(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _localizer)
        {
            _unitOfWork = unitOfWork;

            // التحقق من ID النظام
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage(_localizer["ACADEMIC_SYSTEM_ID_IS_REQUIRED"])
                .MustAsync(AcademicSystemExists)
                .WithMessage(_localizer["ACADEMIC_SYSTEM_NOT_FOUND"]);

            // التحقق من الاسم
            RuleFor(x => x.NameAr)
                .NotEmpty().WithMessage(_localizer["ACADEMIC_SYSTEM_NAME_IS_REQUIRED"])
                .Matches(@"^[\u0600-\u06FF\s]+$")
                .WithMessage(_localizer["NAME_MUST_BE_ARABIC"]);

            RuleFor(x => x.NameEn)
                .NotEmpty().WithMessage(_localizer["ACADEMIC_SYSTEM_NAME_IS_REQUIRED"])
                .Matches(@"^[A-Za-z\s]+$")
                .WithMessage(_localizer["NAME_MUST_BE_ENGLISH"]);

            // التحقق من الأنظمة الفرعية
            RuleForEach(x => x.SubSystemIds)
                .MustAsync(SubSystemExists)
                .WithMessage((dto, subId) => _localizer[$"SUBSYSTEM_NOT_FOUND {subId}"]);

            // التحقق من الدول
            RuleForEach(x => x.CountryIds)
                .MustAsync(CountryExists)
                .WithMessage((dto, countryId) => _localizer[$"COUNTRY_NOT_FOUND {countryId}"]);
        }

        // ✅ تحقق من وجود النظام في قاعدة البيانات
        private async Task<bool> AcademicSystemExists(Guid id, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Repository<GradeX.Domain.Entities.Education.AcademicSystem>()
                .GetAllAsNoTracking(a => a.Id == id)
                .AnyAsync(cancellationToken);
        }

        // ✅ تحقق من وجود الـ SubSystem
        private async Task<bool> SubSystemExists(Guid subSystemId, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Repository<GradeX.Domain.Entities.Education.AcademicSubSystem>()
                .GetAllAsNoTracking(s => s.Id == subSystemId)
                .AnyAsync(cancellationToken);
        }

        // ✅ تحقق من وجود الدولة
        private async Task<bool> CountryExists(Guid countryId, CancellationToken cancellationToken)
        {
            return await _unitOfWork.LKRepository<GradeX.Domain.Entities.LookUps.LKCountries>()
                .GetAllAsNoTracking(c => c.Id == countryId)
                .AnyAsync(cancellationToken);
        }
    }
}
