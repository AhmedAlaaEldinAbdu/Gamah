using GradeX.Application.Features.School.TuitionFees.Dto;

namespace GradeX.Application.Features.School.TuitionFees.Command.Create.Validation
{
    public class InstallmentDtoValidator : AbstractValidator<InstallmentDto>
    {
        public InstallmentDtoValidator()
        {
            RuleFor(x => x.DueDate)
                .NotEmpty().WithMessage("Installment due date is required.");

            RuleFor(x => x.Percentage)
                .GreaterThanOrEqualTo(0).WithMessage("Percentage must be zero or greater.");
        }
    }

}
