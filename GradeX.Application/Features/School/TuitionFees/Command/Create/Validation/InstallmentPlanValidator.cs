using GradeX.Application.Features.School.TuitionFees.Dto;

namespace GradeX.Application.Features.School.TuitionFees.Command.Create.Validation
{
    public class InstallmentPlanValidator : AbstractValidator<InstallmentPlanDto>
    {
        public InstallmentPlanValidator()
        {
            // Validation when distribution type is Percentage
            When(x => x.DistributionType == InstallmentDistributionType.Percentage, () =>
            {
                RuleFor(x => x.InstallmentDto == null || !x.InstallmentDto.Any())
                    .NotNull()
                    .WithMessage("Installments list is required when distribution type is Percentage.");

                //RuleFor(x => x.InstallmentDto.Count)
                //    .Equal(x => x.InstallmentsCount)
                //    .WithMessage("Installments count must match the number of installment items.");

                //RuleFor(x => x.InstallmentDto)
                //    .Must(list => list.Sum(i => i.Percentage) == 100)
                //    .WithMessage("Total percentage of installments must equal 100%.");
            });
        }
    }
}
