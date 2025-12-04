namespace GradeX.Application.Features.Materials.Commands.Update
{
    public class UpdateMaterialValidator : AbstractValidator<UpdateMaterialCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateMaterialValidator(IUnitOfWork unitOfWork)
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
        private bool IsUniqueNameCombination(UpdateMaterialCommand command)
        {
            var dto = command.Dto;

            var exists = _unitOfWork
                .Repository<Domain.Entities.Education.Material>()
                .GetAllAsTracking(f =>
                    !f.IsDeleted &&
                    f.Id != command.Id && // تجاهل نفس العنصر
                    (f.Name == dto.Name || f.NameEn == dto.NameEn))
                .Any();

            return !exists;
        }
    }
}