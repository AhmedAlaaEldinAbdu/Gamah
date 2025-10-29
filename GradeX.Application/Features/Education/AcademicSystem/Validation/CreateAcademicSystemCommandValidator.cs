namespace GradeX.Application.Features.Education.AcademicSystem.Validation
{
    public class CreateAcademicSystemCommandValidator : AbstractValidator<CreateAcademicSystemCommand>
    {
        public CreateAcademicSystemCommandValidator(IUnitOfWork unitOfWork)
        {
            RuleForEach(x => x.Dtos)
                .SetValidator(new CreateAcademicsubsystemDtoValidator(unitOfWork));
        }
    }
}
