namespace GradeX.Application.Features.LookUps.Language.Command.Create
{
    public class CreateLanguageValidator : AbstractValidator<CreateLanguageCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateLanguageValidator(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _localizer)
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
        private bool IsUniqueNameCombination(CreateLanguageCommand command)
        {
            var repository = _unitOfWork.LKRepository<Domain.Entities.LookUps.LKLanguage>();

            var entities = repository.GetAllNoTracking()
                .Where(x => !x.IsDeleted)
                .AsEnumerable(); // هنا التحويل لل memory

            var duplicate = entities.FirstOrDefault(x =>
                command.Dto.ArabicName == x.ArabicName || command.Dto.EnglishName == x.EnglishName);

            return duplicate == null;
        }
    }
}
