using GradeX.Application.Features.School.TuitionFees.Dto;

namespace GradeX.Application.Features.School.TuitionFees.Command.Create.Validation
{
    public class InstallmentDtoValidator : AbstractValidator<InstallmentDto>
    {
        public InstallmentDtoValidator(IStringLocalizer<SharedResource> _localizer)
        {
            RuleFor(x => x.DueDate)
                .NotEmpty().WithMessage(_localizer["InstallmentDueDateIsRequired"]);

            RuleFor(x => x.Percentage)
                .GreaterThanOrEqualTo(0).WithMessage(_localizer["PercentageMustBeZeroOrGreater"]);
        }
    }

}
