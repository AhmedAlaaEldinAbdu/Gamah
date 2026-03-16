using GradeX.Application.Features.School.TuitionFees.Dto;

namespace GradeX.Application.Features.School.TuitionFees.Command.Create.Validation
{
    public class InstallmentPlanValidator : AbstractValidator<InstallmentPlanDto>
    {
        public InstallmentPlanValidator(IStringLocalizer<SharedResource> _localizer)
        {
           

            RuleFor(x => x.InstallmentsCount)
            .NotNull().WithMessage("InstallmentsCountRequired.")
            .GreaterThan(0).WithMessage("InstallmentsCountMustBeGreaterThanZero");

            RuleFor(x => x.InstallmentDto)
                .NotNull().WithMessage("InstallmentItemsListRequired")
                .Must(x => x.Count > 0).WithMessage("InstallmentItemsCannotBeEmpty");

            // Ensure number of items matches InstallmentsCount
            RuleFor(x => x)
                .Must(x => x.InstallmentDto.Count == x.InstallmentsCount)
                .WithMessage("InstallmentsCountMustMatchTheNumberOfInstallmentItems");

            // Ensure dates are unique
            RuleFor(x => x)
                .Must(x => x.InstallmentDto
                    .Select(i => i.DueDate.Date)
                    .Distinct().Count() == x.InstallmentDto.Count)
                .WithMessage("InstallmentDueDatesMustBeUnique");

            // Percentage mode → total = 100
            When(x => x.DistributionType == InstallmentDistributionType.Percentage, () =>
            {
                RuleFor(x => x.InstallmentDto.Sum(i => i.Percentage))
                    .Equal(100)
                    .WithMessage("TotalPercentageOfInstallmentsMustEqual100%");

            });

            // Equal mode → user must not send percentage values
            When(x => x.DistributionType == InstallmentDistributionType.Equal, () =>
            {
                RuleForEach(x => x.InstallmentDto)
                    .Must(i => i.Percentage == null)
                    .WithMessage("PercentageMustn'tBeProvidedWhenDistributionTypeIsEqual");
            });

            // Nested validator
            RuleForEach(x => x.InstallmentDto)
                .SetValidator(new InstallmentDtoValidator(_localizer));
        }
    }
}
