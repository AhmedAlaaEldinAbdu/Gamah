namespace GradeX.Application.Features.LKJobBenefit.Commands.Update
{
    public class UpdateLKJobBenefitValidator : AbstractValidator<UpdateLKJobBenefitCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateLKJobBenefitValidator(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _localizer)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.Dto.NameAr)
                .NotEmpty().WithMessage(_localizer["NAME_IS_REQUIRED"]);

            RuleFor(x => x.Dto.NameEn)
                .NotEmpty().WithMessage(_localizer["NAME_IS_REQUIRED"]);

            RuleFor(x => x)
                .Must(IsUniqueNameCombination)
                .WithMessage(_localizer["THE_COMBINATION_OF_NAME-EN_AND_NAME-AR_MUST_BE_UNIQUE"]);
        }
        private bool IsUniqueNameCombination(UpdateLKJobBenefitCommand command)
        {
            var dto = command.Dto;

            var exists = _unitOfWork
                .LKRepository<Domain.Entities.LookUps.LKJobBenefit>()
                .GetAllAsTracking(f =>
                    !f.IsDeleted &&
                    f.Id != command.Id && // تجاهل نفس العنصر
                    (f.ArabicName == dto.NameAr || f.EnglishName == dto.NameEn))
                .Any();

            return !exists;
        }
    }
}