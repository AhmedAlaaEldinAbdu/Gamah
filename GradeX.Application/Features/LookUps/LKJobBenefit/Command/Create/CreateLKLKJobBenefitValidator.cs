namespace GradeX.Application.Features.LKJobBenefit.Commands.Create
{
    public class CreateLKLKJobBenefitValidator : AbstractValidator<CreateLKJobBenefitCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateLKLKJobBenefitValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.Dto.NameAr)
                .NotEmpty().WithMessage("NAME_IS_REQUIRED")
                .Matches(@"^[\u0600-\u06FF\s]+$")
                .WithMessage("NAME_MUST_BE_ARABIC");

            RuleFor(x => x.Dto.NameEn)
                .NotEmpty().WithMessage("NAME_IS_REQUIRED")
                .Matches(@"^[A-Za-z\s]+$")
                .WithMessage("NAME_MUST_BE_ENGLISH");

            RuleFor(x => x)
                .Must(IsUniqueNameCombination)
                .WithMessage("The combination of NameAr and NameEn must be unique.");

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
