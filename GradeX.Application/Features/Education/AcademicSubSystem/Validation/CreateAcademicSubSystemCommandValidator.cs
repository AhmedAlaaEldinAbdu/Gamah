using GradeX.Application.Features.Education.AcademicSubSystem.Commands.CreateAcademicSubSystem;

namespace GradeX.Application.Features.Education.AcademicSubSystem.Validation
{
    public class CreateAcademicSubSystemCommandValidator : AbstractValidator<CreateAcademicSubSystemCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateAcademicSubSystemCommandValidator(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _localizer)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.NameAr)
                .NotEmpty().WithMessage(_localizer[_localizer["NAME_AR_REQUIRED"]])
                .Matches(_localizer[@"^[\u0600-\u06FF\s]+$"]).WithMessage(_localizer["NAME_AR_INVALID_FORMAT"])
                .MustAsync(async (nameAr, cancellation) => !await IsArabicNameDuplicate(nameAr))
                .WithMessage(_localizer["NAME_AR_ALREADY_EXISTS"]);

            RuleFor(x => x.NameEn)
                .NotEmpty().WithMessage(_localizer["NAME_EN_REQUIRED"])
                .Matches(_localizer[@"^[A-Za-z\s]+$"]).WithMessage(_localizer["NAME_EN_INVALID_FORMAT"])
                .MustAsync(async (nameEn, cancellation) => !await IsEnglishNameDuplicate(nameEn))
                .WithMessage(_localizer["NAME_EN_ALREADY_EXISTS"]);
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

