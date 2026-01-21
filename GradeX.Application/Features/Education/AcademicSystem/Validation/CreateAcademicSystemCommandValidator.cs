namespace GradeX.Application.Features.Education.AcademicSystem.Validation
{
    public class CreateAcademicSystemCommandValidator : AbstractValidator<CreateAcademicSystemCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        public CreateAcademicSystemCommandValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleForEach(x => x.Dtos)
                .ChildRules(dto =>
                {
                    dto.RuleFor(ac => ac.NameAr)
                        .NotEmpty().WithMessage("NAME_IS_REQUIRED")
                        .Matches(@"^[\u0600-\u06FF\s]+$").WithMessage("NAME_MUST_BE_ARABIC");

                    dto.RuleFor(ac => ac.NameEn)
                        .NotEmpty().WithMessage("NAME_IS_REQUIRED")
                        .Matches(@"^[A-Za-z\s]+$").WithMessage("NAME_MUST_BE_ENGLISH");
                });

        }
    }
}
