
using GradeX.Application.Features.LKQualifications.Commands.Update;

namespace GradeX.Application.Features.LKAdministrativePositions.Commands.Update
{
    public class UpdateLKAdministrativePositionValidator : AbstractValidator<UpdateLKAdministrativePositionCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateLKAdministrativePositionValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.Dto.ArabicName)
    .NotEmpty().WithMessage("NAME_IS_REQUIRED")
    .Matches(@"^[\u0600-\u06FF\s]+$")
    .WithMessage("NAME_MUST_BE_ARABIC");

            RuleFor(x => x.Dto.EnglishName)
                .NotEmpty().WithMessage("NAME_IS_REQUIRED")
                .Matches(@"^[A-Za-z\s]+$")
                .WithMessage("NAME_MUST_BE_ENGLISH");

            RuleFor(x => x)
                .Must(IsUniqueNameCombination)
                .WithMessage("The combination of NameAr and NameEn must be unique.");




        }
        private bool IsUniqueNameCombination(UpdateLKAdministrativePositionCommand command)
        {
            var dto = command.Dto;

            var exists = _unitOfWork
                .LKRepository<Domain.Entities.LookUps.LKAdministrativePosition>()
                .GetAllAsTracking(f =>
                    !f.IsDeleted &&
                    f.Id != command.Id && // تجاهل نفس العنصر
                    (f.ArabicName == dto.ArabicName || f.EnglishName == dto.EnglishName))
                .Any();

            return !exists;
        }


    }
}