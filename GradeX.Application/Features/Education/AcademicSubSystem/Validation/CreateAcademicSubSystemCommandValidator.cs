
using FluentValidation;
using GradeX.Application.Features.Education.AcademicSubSystem.Commands.CreateAcademicSubSystem;
using GradeX.Infrastructure.UnitOfWorks;
using Microsoft.EntityFrameworkCore;

namespace GradeX.Application.Features.Education.AcademicSubSystem.Validation
{
    public class CreateAcademicSubSystemCommandValidator : AbstractValidator<CreateAcademicSubSystemCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateAcademicSubSystemCommandValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.NameAr)
                .NotEmpty().WithMessage("NAME_AR_REQUIRED")
                .Matches(@"^[\u0600-\u06FF\s]+$").WithMessage("NAME_AR_INVALID_FORMAT")
                .MustAsync(async (nameAr, cancellation) => !await IsArabicNameDuplicate(nameAr))
                .WithMessage("NAME_AR_ALREADY_EXISTS");

            RuleFor(x => x.NameEn)
                .NotEmpty().WithMessage("NAME_EN_REQUIRED")
                .Matches(@"^[A-Za-z\s]+$").WithMessage("NAME_EN_INVALID_FORMAT")
                .MustAsync(async (nameEn, cancellation) => !await IsEnglishNameDuplicate(nameEn))
                .WithMessage("NAME_EN_ALREADY_EXISTS");
        }

        private async Task<bool> IsArabicNameDuplicate(string nameAr)
        {
            var repo = _unitOfWork.Repository<Domain.Entities.Education.AcademicSubSystem>();
            return await repo.GetAllNoTracking()
                .AnyAsync(x => x.NameAr.ToLower() == nameAr.ToLower());
        }

        private async Task<bool> IsEnglishNameDuplicate(string nameEn)
        {
            var repo = _unitOfWork.Repository<Domain.Entities.Education.AcademicSubSystem>();
            return await repo.GetAllNoTracking()
                .AnyAsync(x => x.NameEn.ToLower() == nameEn.ToLower());
        }
    }
}

