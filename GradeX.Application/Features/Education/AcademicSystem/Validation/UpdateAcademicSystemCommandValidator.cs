using FluentValidation;
using GradeX.Application.Features.Education.AcademicSystem.Dtos;
using GradeX.Application.Features.Education.AcademicSystems.Command.UpdateAcademicSystem;
using GradeX.Infrastructure.UnitOfWorks;
using Microsoft.EntityFrameworkCore;

namespace GradeX.Application.Features.Education.AcademicSystem.Validation
{
    public class UpdateAcademicSystemCommandValidator : AbstractValidator<UpdateAcademicSystemCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateAcademicSystemCommandValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            // تحقق من أن القائمة نفسها مش فاضية
            RuleFor(x => x.Dtos)
                .NotEmpty().WithMessage("ACADEMIC_SYSTEM_LIST_REQUIRED");

            // تحقق من كل عنصر في القائمة
            RuleForEach(x => x.Dtos).SetValidator(new AcademicSystemItemValidator(_unitOfWork));
        }
    }

    /// <summary>
    /// Validator خاص بكل عنصر (AcademicSystemDto) داخل القائمة
    /// </summary>
    public class AcademicSystemItemValidator : AbstractValidator<AcademicSystemDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public AcademicSystemItemValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            // التحقق من ID النظام
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("ACADEMIC_SYSTEM_ID_IS_REQUIRED")
                .MustAsync(AcademicSystemExists)
                .WithMessage("ACADEMIC_SYSTEM_NOT_FOUND");

            // التحقق من الاسم
            RuleFor(x => x.NameAr)
                .NotEmpty().WithMessage("ACADEMIC_SYSTEM_NAME_IS_REQUIRED")
                .Matches(@"^[\u0600-\u06FF\s]+$") 
                .WithMessage("NAME_MUST_BE_ARABIC");

            RuleFor(x => x.NameEn)
                .NotEmpty().WithMessage("ACADEMIC_SYSTEM_NAME_IS_REQUIRED")
                .Matches(@"^[A-Za-z\s]+$") 
                .WithMessage("NAME_MUST_BE_ENGLISH");

            // التحقق من الأنظمة الفرعية
            RuleForEach(x => x.SubSystemIds)
                .MustAsync(SubSystemExists)
                .WithMessage((dto, subId) => $"SUBSYSTEM_NOT_FOUND: {subId}");

            // التحقق من الدول
            RuleForEach(x => x.CountryIds)
                .MustAsync(CountryExists)
                .WithMessage((dto, countryId) => $"COUNTRY_NOT_FOUND: {countryId}");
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
