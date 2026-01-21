namespace GradeX.Application.Features.Materials.Commands.Create
{
    public class CreateMaterialValidator : AbstractValidator<CreateMaterialCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateMaterialValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.Dto.Name)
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
