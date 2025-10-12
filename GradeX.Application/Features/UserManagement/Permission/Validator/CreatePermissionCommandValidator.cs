

using FluentValidation;
using GradeX.Application.Features.UserManagement.Permission.Commands.CreatePermission;

namespace GradeX.Application.Features.UserManagement.Permission.Validation
{
    public class CreatePermissionCommandValidator : AbstractValidator<CreatePermissionCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreatePermissionCommandValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.code)
                .NotEmpty().WithMessage("CODE_REQUIRED")
                .MustAsync(BeUniqueCode).WithMessage("CODE_ALREADY_EXISTS");

            RuleFor(x => x.ArabicName)
                .NotEmpty().WithMessage("ARABIC_NAME_REQUIRED")
                .Matches(@"^[\u0600-\u06FF\s]+$").WithMessage("ARABIC_NAME_INVALID_FORMAT") 
                .MaximumLength(100).WithMessage("ARABIC_NAME_MAX_100")
                .MustAsync(BeUniqueArabicName).WithMessage("ARABIC_NAME_ALREADY_EXISTS");

            RuleFor(x => x.EnglishName)
                .NotEmpty().WithMessage("ENGLISH_NAME_REQUIRED")
                .Matches(@"^[A-Za-z\s]+$").WithMessage("ENGLISH_NAME_INVALID_FORMAT") 
                .MaximumLength(100).WithMessage("ENGLISH_NAME_MAX_100")
                .MustAsync(BeUniqueEnglishName).WithMessage("ENGLISH_NAME_ALREADY_EXISTS");

            RuleFor(x => x.Category)
                .IsInEnum().WithMessage("INVALID_PERMISSION_CATEGORY");
        }

        private async Task<bool> BeUniqueCode(string code, CancellationToken cancellationToken)
        {
            var repo = _unitOfWork.Repository<Domain.Entities.UserManagement.Permission>();
            return !await repo.GetAllNoTracking()
                              .AnyAsync(x => x.code.ToLower() == code.ToLower(), cancellationToken);
        }

        private async Task<bool> BeUniqueArabicName(string arabicName, CancellationToken cancellationToken)
        {
            var repo = _unitOfWork.Repository<Domain.Entities.UserManagement.Permission>();
            return !await repo.GetAllNoTracking()
                              .AnyAsync(x => x.ArabicName.ToLower() == arabicName.ToLower(), cancellationToken);
        }

        private async Task<bool> BeUniqueEnglishName(string englishName, CancellationToken cancellationToken)
        {
            var repo = _unitOfWork.Repository<Domain.Entities.UserManagement.Permission>();
            return !await repo.GetAllNoTracking()
                              .AnyAsync(x => x.EnglishName.ToLower() == englishName.ToLower(), cancellationToken);
        }
    }
}
