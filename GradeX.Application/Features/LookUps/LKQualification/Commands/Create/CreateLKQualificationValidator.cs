namespace GradeX.Application.Features.LKQualifications.Commands.Create
{
    public class CreateLKQualificationValidator : AbstractValidator<CreateLKQualificationCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateLKQualificationValidator(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _localizer)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.Dto.NameAr)
                .NotEmpty().WithMessage(_localizer["NAME_IS_REQUIRED"])
                .Matches(@"^[\u0600-\u06FF\s]+$")
                .WithMessage(_localizer["NAME_MUST_BE_ARABIC"]);

            RuleFor(x => x.Dto.NameEn)
                .NotEmpty().WithMessage(_localizer["NAME_IS_REQUIRED"])
                .Matches(@"^[A-Za-z\s]+$")
                .WithMessage(_localizer["NAME_MUST_BE_ENGLISH"]);

            RuleFor(x => x)
                .Must(IsUniqueNameCombination)
                .WithMessage(_localizer["THE_COMBINATION_OF_NAME-EN_AND_NAME-AR_MUST_BE_UNIQUE"]);

        }
        private bool IsUniqueNameCombination(CreateLKQualificationCommand command)
        {
            var repository = _unitOfWork.LKRepository<Domain.Entities.LookUps.LKQualification>();

            var entities = repository.GetAllNoTracking()
                .Where(x => !x.IsDeleted)
                .AsEnumerable(); // هنا التحويل لل memory

            var duplicate = entities.FirstOrDefault(x =>
                command.Dto.NameAr == x.ArabicName || command.Dto.NameEn == x.EnglishName);

            return duplicate == null;
        }
    }
}
