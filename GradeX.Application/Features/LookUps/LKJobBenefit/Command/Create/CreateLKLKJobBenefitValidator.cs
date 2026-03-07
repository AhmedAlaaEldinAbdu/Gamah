namespace GradeX.Application.Features.LKJobBenefit.Commands.Create
{
    public class CreateLKLKJobBenefitValidator : AbstractValidator<CreateLKJobBenefitCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateLKLKJobBenefitValidator(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _localizer)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.Dto.NameAr)
                .NotEmpty().WithMessage(_localizer["NAME_IS_REQUIRED"])
                .Matches(_localizer[@"^[\u0600-\u06FF\s]+$"])
                .WithMessage(_localizer["NAME_MUST_BE_ARABIC"]);

            RuleFor(x => x.Dto.NameEn)
                .NotEmpty().WithMessage(_localizer["NAME_IS_REQUIRED"])
                .Matches(_localizer[@"^[A-Za-z\s]+$"])
                .WithMessage(_localizer["NAME_MUST_BE_ENGLISH"]);

            RuleFor(x => x)
                .Must(IsUniqueNameCombination)
                .WithMessage(_localizer["THE_COMBINATION_OF_NAME-EN_AND_NAME-AR_MUST_BE_UNIQUE"]);

        }
        private bool IsUniqueNameCombination(CreateLKJobBenefitCommand command)
        {
            var repository = _unitOfWork.LKRepository<Domain.Entities.LookUps.LKJobBenefit>();

            var entities = repository.GetAllNoTracking()
                .Where(x => !x.IsDeleted)
                .AsEnumerable(); // هنا التحويل لل memory

            var duplicate = entities.FirstOrDefault(x =>
                command.Dto.NameAr == x.ArabicName || command.Dto.NameEn == x.EnglishName);

            return duplicate == null;
        }
    }
}
