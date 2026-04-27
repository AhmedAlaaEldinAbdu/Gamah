namespace GradeX.Application.Features.Materials.Commands.Create
{
    public class CreateMaterialValidator : AbstractValidator<CreateMaterialCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateMaterialValidator(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _localizer)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.Dto.Name)
                .NotEmpty().WithMessage(_localizer["NAME_IS_REQUIRED"])
                .Matches(@"^[\u0600-\u06FF\s]+$")
                .WithMessage(_localizer["NAME_MUST_BE_ARABIC"]);

            RuleFor(x => x.Dto.NameEn)
                .NotEmpty().WithMessage(_localizer["NAME_IS_REQUIRED"])
                .Matches(@"^[A-Za-z\s]+$")
                .WithMessage(_localizer["NAME_MUST_BE_ENGLISH"]);

            //RuleFor(x => x)
            //    .Must(IsUniqueNameCombination)
            //    .WithMessage(_localizer["THE_COMBINATION_OF_NAME-EN_AND_NAME-AR_MUST_BE_UNIQUE"]);
        }

        private bool IsUniqueNameCombination(CreateMaterialCommand command)
        {
            var repository = _unitOfWork.Repository<Domain.Entities.Education.Material>();

            var facilities = repository.GetAllNoTracking()
                .Where(x => !x.IsDeleted)
                .AsEnumerable(); // هنا التحويل لل memory

            var duplicate = facilities.FirstOrDefault(x =>
                command.Dto.Name == x.Name || command.Dto.NameEn == x.NameEn);

            return duplicate == null;
        }
    }
}
