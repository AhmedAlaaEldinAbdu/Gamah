namespace GradeX.Application.Features.LookUps.Language.Command.Update
{
    public class UpdateLanguageValidator : AbstractValidator<UpdateLanguageCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateLanguageValidator(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _localizer)
        {
            _unitOfWork = unitOfWork;
            RuleFor(x => x.Dto.ArabicName)
                .NotEmpty().WithMessage(_localizer["NAME_IS_REQUIRED"])
                .Matches(@"^[\u0600-\u06FF\s]+$")
                .WithMessage(_localizer["NAME_MUST_BE_ARABIC"]);

            RuleFor(x => x.Dto.EnglishName)
                .NotEmpty().WithMessage(_localizer["NAME_IS_REQUIRED"])
                .Matches(@"^[A-Za-z\s]+$")
                .WithMessage(_localizer["NAME_MUST_BE_ENGLISH"]);

            RuleFor(x => x)
                .Must(IsUniqueNameCombination)
                .WithMessage(_localizer["THE_COMBINATION_OF_NAME-EN_AND_NAME-AR_MUST_BE_UNIQUE"]);
        }
        private bool IsUniqueNameCombination(UpdateLanguageCommand command)
        {
            var dto = command.Dto;

            var exists = _unitOfWork
                .LKRepository<Domain.Entities.LookUps.LKLanguage>()
                .GetAllAsTracking(f =>
                    !f.IsDeleted &&
                    f.Id != command.Id && // تجاهل نفس العنصر
                    (f.ArabicName == dto.ArabicName || f.EnglishName == dto.EnglishName))
                .Any();

            return !exists;
        }
    }
}
