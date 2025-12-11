using GradeX.Application.Features.School.TuitionFees.Dto;

namespace GradeX.Application.Features.School.TuitionFees.Command.Create.Validation
{
    public class InstallmentPlanValidator : AbstractValidator<InstallmentPlanDto>
    {
        public InstallmentPlanValidator()
        {
           

            RuleFor(x => x.InstallmentsCount)
            .NotNull().WithMessage("Installments count is required.")
            .GreaterThan(0).WithMessage("Installments count must be greater than zero.");

            RuleFor(x => x.InstallmentDto)
                .NotNull().WithMessage("Installment items list is required.")
                .Must(x => x.Count > 0).WithMessage("Installment items cannot be empty.");

            // Ensure number of items matches InstallmentsCount
            RuleFor(x => x)
                .Must(x => x.InstallmentDto.Count == x.InstallmentsCount)
                .WithMessage("Installments count must match the number of installment items.");

            // Ensure dates are unique
            RuleFor(x => x)
                .Must(x => x.InstallmentDto
                    .Select(i => i.DueDate.Date)
                    .Distinct().Count() == x.InstallmentDto.Count)
                .WithMessage("Installment due dates must be unique.");

            // Percentage mode → total = 100
            When(x => x.DistributionType == InstallmentDistributionType.Percentage, () =>
            {
                RuleFor(x => x.InstallmentDto.Sum(i => i.Percentage))
                    .Equal(100)
                    .WithMessage("Total percentage of installments must equal 100%.");
            });

            // Equal mode → user must not send percentage values
            When(x => x.DistributionType == InstallmentDistributionType.Equal, () =>
            {
                RuleForEach(x => x.InstallmentDto)
                    .Must(i => i.Percentage == 0 || i.Percentage == null)
                    .WithMessage("Percentage must not be provided when distribution is equal.");
            });

            // Nested validator
            RuleForEach(x => x.InstallmentDto)
                .SetValidator(new InstallmentDtoValidator());
        }
    }
}
