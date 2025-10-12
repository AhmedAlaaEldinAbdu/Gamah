
using FluentValidation;
using GradeX.Application.Features.UserManagement.Permission.Commands.UpdatePermission;

namespace GradeX.Application.Features.UserManagement.Permission.Validator
{
    public class UpdatePermissionCommandValidator : AbstractValidator<UpdatePermissionCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdatePermissionCommandValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("PERMISSION_ID_REQUIRED")
                .MustAsync(PermissionExists).WithMessage("PERMISSION_NOT_FOUND");

            RuleFor(x => x.Code)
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

        private async Task<bool> PermissionExists(Guid id, CancellationToken cancellationToken)
        {
            var repo = _unitOfWork.Repository<Domain.Entities.UserManagement.Permission>();
            return await repo.GetAllNoTracking()
                             .AnyAsync(x => x.Id == id, cancellationToken);
        }

        private async Task<bool> BeUniqueCode(UpdatePermissionCommand command, string code, CancellationToken cancellationToken)
        {
            var repo = _unitOfWork.Repository<Domain.Entities.UserManagement.Permission>();
            return !await repo.GetAllNoTracking()
                              .AnyAsync(x => x.code.ToLower() == code.ToLower() && x.Id != command.Id, cancellationToken);
        }

        private async Task<bool> BeUniqueArabicName(UpdatePermissionCommand command, string arabicName, CancellationToken cancellationToken)
        {
            var repo = _unitOfWork.Repository<Domain.Entities.UserManagement.Permission>();
            return !await repo.GetAllNoTracking()
                              .AnyAsync(x => x.ArabicName.ToLower() == arabicName.ToLower() && x.Id != command.Id, cancellationToken);
        }

        private async Task<bool> BeUniqueEnglishName(UpdatePermissionCommand command, string englishName, CancellationToken cancellationToken)
        {
            var repo = _unitOfWork.Repository<Domain.Entities.UserManagement.Permission>();
            return !await repo.GetAllNoTracking()
                              .AnyAsync(x => x.EnglishName.ToLower() == englishName.ToLower() && x.Id != command.Id, cancellationToken);
        }
    }
}
