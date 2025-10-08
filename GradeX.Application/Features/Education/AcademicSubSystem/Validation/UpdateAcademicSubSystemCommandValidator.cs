
using FluentValidation;
using GradeX.Application.Features.Education.AcademicSubSystem.Commands.UpdateAcademicSubSystem;
using GradeX.Infrastructure.UnitOfWorks;
using Microsoft.EntityFrameworkCore;

namespace GradeX.Application.Features.Education.AcademicSubSystem.Validation
{
    public class UpdateAcademicSubSystemCommandValidator : AbstractValidator<UpdateAcademicSubSystemCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateAcademicSubSystemCommandValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("ID_REQUIRED")
                .MustAsync(GradeExists).WithMessage("NOT_FOUND");


            RuleFor(x => x.NameAr)
                .NotEmpty().WithMessage("NAME_AR_REQUIRED")
                .Matches(@"^[\u0600-\u06FF\s]+$").WithMessage("NAME_AR_INVALID_FORMAT")
                .MustAsync(async (command, nameAr, cancellation) => !await IsArabicNameDuplicate(command.Id, nameAr))
                .WithMessage("NAME_AR_ALREADY_EXISTS");

            RuleFor(x => x.NameEn)
                .NotEmpty().WithMessage("NAME_EN_REQUIRED")
                .Matches(@"^[A-Za-z\s]+$").WithMessage("NAME_EN_INVALID_FORMAT")
                .MustAsync(async (command, nameEn, cancellation) => !await IsEnglishNameDuplicate(command.Id, nameEn))
                .WithMessage("NAME_EN_ALREADY_EXISTS");
        }

        private async Task<bool> IsArabicNameDuplicate(Guid id, string nameAr)
        {
            var repo = _unitOfWork.Repository<Domain.Entities.Education.AcademicSubSystem>();
            return await repo.GetAllNoTracking()
                .AnyAsync(x => x.Id != id && x.NameAr.ToLower() == nameAr.ToLower());
        }

        private async Task<bool> IsEnglishNameDuplicate(Guid id, string nameEn)
        {
            var repo = _unitOfWork.Repository<Domain.Entities.Education.AcademicSubSystem>();
            return await repo.GetAllNoTracking()
                .AnyAsync(x => x.Id != id && x.NameEn.ToLower() == nameEn.ToLower());
        }
        private async Task<bool> GradeExists(Guid gradeId, CancellationToken cancellationToken)
        {
            var repo = _unitOfWork.Repository<Domain.Entities.Education.AcademicSubSystem>();
            return await repo.GetAllNoTracking().AnyAsync(x => x.Id == gradeId, cancellationToken);
        }
    }
}

