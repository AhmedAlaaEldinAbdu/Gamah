namespace GradeX.Application.Features.Education.AcademicSystem.Validation
{
    public class CreateAcademicSystemCommandValidator : AbstractValidator<CreateAcademicSystemCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        public CreateAcademicSystemCommandValidator(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _localizer)
        {
            _unitOfWork = unitOfWork;

            RuleForEach(x => x.Dtos)
                .ChildRules(dto =>
                {
                    dto.RuleFor(ac => ac.NameAr)
                        .NotEmpty().WithMessage(_localizer["NAME_IS_REQUIRED"]);

                    dto.RuleFor(ac => ac.NameEn)
                        .NotEmpty().WithMessage(_localizer["NAME_IS_REQUIRED"]);
                });

        }
    }
}
